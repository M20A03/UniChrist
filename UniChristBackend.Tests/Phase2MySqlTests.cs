using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;
using Xunit;

namespace UniChristBackend.Tests;

public sealed class Phase2MySqlTests
{
    [Fact]
    [Trait("Category", "MySql")]
    public async Task AuthOwnershipAndLeaveWorkflowPersistInMySql()
    {
        var connection = Environment.GetEnvironmentVariable("UNICHRIST_CONNECTION_STRING");
        Assert.False(string.IsNullOrWhiteSpace(connection), "Set an isolated test-only UNICHRIST_CONNECTION_STRING.");
        var parsed = new MySqlConnector.MySqlConnectionStringBuilder(connection);
        Assert.Equal("unichrist_phase2_ci", parsed.Database);
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        const string password = "Synthetic-CI-fixture-only!2026";
        int studentId, otherId, reviewerId, outsideId;
        var suffix = Guid.NewGuid().ToString("N")[..10];

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            await db.Database.EnsureCreatedAsync();
            // Exercise the additive DDL on an explicitly named disposable CI database, never Railway.
            Assert.Equal("unichrist_phase2_ci", db.Database.GetDbConnection().Database);
            foreach(var table in new[]{"phase3_cafeteria_photos","phase3_cafeteria_checkouts","phase3_parking_reservations","phase3_notifications","phase2_vendor_assignments","phase2_print_documents","phase2_print_jobs","phase2_resources","phase2_lost_claims","phase2_reservations","phase2_scores","phase2_attendance","phase2_library_requests","phase2_medical_requests","phase2_lost_found","phase2_offerings"})
                await db.Database.ExecuteSqlRawAsync("DROP TABLE IF EXISTS "+table);
            await Phase2Schema.ApplyAsync(db);
            await Phase2Schema.ApplyAsync(db);
            await Phase2Schema.CheckAsync(db);
            // Model the previous release in the disposable CI schema. An older database
            // should fail readiness without leaking details, until additive setup runs.
            Assert.Equal("unichrist_phase2_ci", db.Database.GetDbConnection().Database);
            await db.Database.ExecuteSqlRawAsync("DROP TABLE IF EXISTS phase3_class_notices");
            using var missingNoticeTable = await client.GetAsync("/health/ready");
            Assert.Equal(HttpStatusCode.ServiceUnavailable,missingNoticeTable.StatusCode);
            Assert.Equal("{\"status\":\"not_ready\"}",await missingNoticeTable.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK,(await client.GetAsync("/health/live")).StatusCode);
            await Phase2Schema.ApplyAsync(db);
            await Phase2Schema.ApplyAsync(db);
            await Phase2Schema.CheckAsync(db);
            var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();
            var studentRole = await db.Roles.FirstOrDefaultAsync(x => x.RoleName == "STUDENT") ?? new Role { RoleName = "STUDENT" };
            var facultyRole = await db.Roles.FirstOrDefaultAsync(x => x.RoleName == "FACULTY") ?? new Role { RoleName = "FACULTY" };
            var school = new School { SchoolName = "CI school " + suffix };
            var d1 = new Department { School = school, DeptName = "CI A " + suffix };
            var d2 = new Department { School = school, DeptName = "CI B " + suffix };
            User NewUser(string code, Role role) {
                var user = new User { Role = role, RegisterNumber = code + suffix, FullName = "Synthetic " + code, Email = code + suffix + "@example.invalid" };
                user.PasswordHash = passwords.HashPassword(user, password);
                return user;
            }
            var student = NewUser("STU", studentRole);
            var other = NewUser("OTHER", studentRole);
            var reviewer = NewUser("FAC", facultyRole);
            var outside = NewUser("OUT", facultyRole);
            db.Students.AddRange(new Student { User = student, Department = d1 }, new Student { User = other, Department = d2 });
            db.Faculties.AddRange(new Faculty { User = reviewer, Department = d1 }, new Faculty { User = outside, Department = d2 });
            await db.SaveChangesAsync();
            studentId = student.UserId; otherId = other.UserId; reviewerId = reviewer.UserId; outsideId = outside.UserId;
        }

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);

        var unauthenticated = await client.GetAsync("/api/CafeteriaApi/orders/" + studentId);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        var wrong = await client.PostAsJsonAsync("/api/AuthApi/login", new LoginRequestDto { RegisterNumberOrEmail = "STU" + suffix, Password = "incorrect" });
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        var login = await client.PostAsJsonAsync("/api/AuthApi/login", new LoginRequestDto { RegisterNumberOrEmail = "STU" + suffix, Password = password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var result = await login.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(result);
        Assert.Equal(studentId, result!.UserId);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/CafeteriaApi/orders/" + studentId)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/CafeteriaApi/orders/" + otherId)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/ParkingApi/logs")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/ParkingApi/toggle", new { slotId = 1, isOccupied = true, vehicleRegNumber = "SYNTHETIC" })).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid-token");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/CafeteriaApi/orders/" + studentId)).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/leave-requests/mine")).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/leave-requests/review-queue")).StatusCode);
        using (var scope = factory.Services.CreateScope())
        {
            var grievance = scope.ServiceProvider.GetRequiredService<IGrievanceService>();
            var (ok, ticket, _) = await grievance.LodgeGrievanceAsync(new CreateGrievanceDto { StudentId = studentId, TicketSubject = "Synthetic audit", Description = "Isolated database only" });
            Assert.True(ok);
            Assert.Single(await grievance.GetGrievancesAsync(reviewerId: reviewerId));
            Assert.Empty(await grievance.GetGrievancesAsync(reviewerId: outsideId));
            Assert.False((await grievance.UpdateStatusAsync(ticket, new UpdateGrievanceStatusDto { ChangedByUserId = outsideId, NewStatus = "RESOLVED" }, outsideId)).Success);
        }
        // A disposable fixture: two accounts compete for the final unit.
        int vendorId, itemId, otherVendorId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var block = new CampusBlock { BlockCode = "CI" + suffix, BlockName = "Synthetic block" };
            var vendor = new CafeteriaVendor { VendorName = "Synthetic outlet", Block = block };
            var otherVendor = new CafeteriaVendor { VendorName = "Other synthetic outlet", Block = block };
            var item = new CafeteriaItem { Vendor = vendor, ItemName = "Synthetic item", Price = 10m, CurrentStockQty = 1 };
            db.CafeteriaVendors.Add(otherVendor);
            db.CafeteriaItems.Add(item);
            await db.SaveChangesAsync();
            vendorId = vendor.VendorId; itemId = item.ItemId; otherVendorId = otherVendor.VendorId;
        }
        async Task<bool> Order(int userId, int outlet)
        {
            using var scope = factory.Services.CreateScope();
            var svc = scope.ServiceProvider.GetRequiredService<ICafeteriaService>();
            var (ok, _, _) = await svc.PlaceOrderAsync(new CreateOrderRequestDto { UserId = userId, VendorId = outlet, Items = new List<CreateOrderItemDto> { new() { ItemId = itemId, Quantity = 1 } } });
            return ok;
        }
        Assert.False(await Order(studentId, otherVendorId));
        var results = await Task.WhenAll(Order(studentId, vendorId), Order(otherId, vendorId));
        Assert.Single(results.Where(ok => ok));
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            Assert.Equal(0, (await db.CafeteriaItems.FindAsync(itemId))!.CurrentStockQty);
            Assert.Equal(1, await db.CafeteriaOrders.CountAsync(o => o.VendorId == vendorId));
        }
        // Distinct products ordered concurrently must not reuse pickup tokens.
        int itemA, itemB, parkingId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var a = new CafeteriaItem { VendorId = vendorId, ItemName = "CI A", Price = 5m, CurrentStockQty = 1 };
            var b = new CafeteriaItem { VendorId = vendorId, ItemName = "CI B", Price = 6m, CurrentStockQty = 1 };
            var blockId = await db.CafeteriaVendors.Where(v => v.VendorId == vendorId).Select(v => v.BlockId).SingleAsync();
            var slot = new ParkingSlot { BlockId = blockId, SlotCode = "CI-" + suffix };
            db.AddRange(a, b, slot);
            await db.SaveChangesAsync();
            itemA = a.ItemId; itemB = b.ItemId; parkingId = slot.SlotId;
        }
        async Task<OrderResponseDto?> Buy(int id)
        {
            using var scope = factory.Services.CreateScope();
            var svc = scope.ServiceProvider.GetRequiredService<ICafeteriaService>();
            var result = await svc.PlaceOrderAsync(new CreateOrderRequestDto { UserId = studentId, VendorId = vendorId, Items = new List<CreateOrderItemDto> { new() { ItemId = id, Quantity = 1 } } });
            Assert.True(result.Success, result.Error);
            return result.Order;
        }
        var unique = await Task.WhenAll(Buy(itemA), Buy(itemB));
        Assert.All(unique, order => Assert.Equal(order!.OrderId + 1000, order.TokenNumber));
        Assert.NotEqual(unique[0]!.TokenNumber, unique[1]!.TokenNumber);
        var future = DateTime.UtcNow.AddMinutes(330).AddDays(1);
        var reserveDay = DateOnly.FromDateTime(future);
        async Task<bool> ReserveParking(int owner,string reg)
        {
            using var scope = factory.Services.CreateScope();
            var svc = scope.ServiceProvider.GetRequiredService<ParkingReservationService>();
            return (await svc.BookAsync(owner,parkingId,reserveDay,10,reg,"FOUR_WHEELER")).Success;
        }
        Assert.Single((await Task.WhenAll(ReserveParking(studentId,"CI-A"+suffix),ReserveParking(otherId,"CI-B"+suffix))).Where(ok=>ok));
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var row = await db.ParkingReservations.SingleAsync(x=>x.SlotId==parkingId&&x.Active==1);
            var svc = scope.ServiceProvider.GetRequiredService<ParkingReservationService>();
            Assert.False(await svc.CancelAsync(row.StudentId==studentId?otherId:studentId,row.Id));
            Assert.True(await svc.CancelAsync(row.StudentId,row.Id));
        }
        Assert.True(await ReserveParking(studentId,"CI-C"+suffix));
        async Task<bool> Park(string reg)
        {
            using var scope = factory.Services.CreateScope();
            var svc = scope.ServiceProvider.GetRequiredService<IParkingService>();
            return (await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = parkingId, IsOccupied = true, VehicleRegNumber = reg, UserId = studentId })).Success;
        }
        Assert.Single((await Task.WhenAll(Park("SYNTH-A"), Park("SYNTH-B"))).Where(ok => ok));
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var slot = await db.ParkingSlots.FindAsync(parkingId);
            var log = Assert.Single(await db.ParkingLogs.Where(x => x.SlotId == parkingId && x.ExitTimestamp == null).ToListAsync());
            Assert.Equal(slot!.AssignedVehicleReg, log.VehicleRegNumber);
            var svc = scope.ServiceProvider.GetRequiredService<IParkingService>();
            Assert.True((await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = parkingId, IsOccupied = false })).Success);
            Assert.True((await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = parkingId, IsOccupied = false })).Success);
            Assert.False(await db.ParkingLogs.AnyAsync(x => x.SlotId == parkingId && x.ExitTimestamp == null));
        }
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/InfrastructureApi/status")).StatusCode);
        int requestId;
        var date = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5.5));
        using (var scope = factory.Services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<LeaveRequestService>();
            Assert.False((await service.SubmitAsync(studentId, "INVALID", date, "test")).Success);
            Assert.False((await service.SubmitAsync(studentId, "BLUE", date, new string('x',501))).Success);
            var submit = await client.PostAsJsonAsync("/api/leave-requests", new { formType = "BLUE", absenceDate = date, reason = "Synthetic event duty" });
            Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        }
        var own = Assert.Single((await client.GetFromJsonAsync<List<LeaveRequestRow>>("/api/leave-requests/mine"))!);
        Assert.Equal("PENDING", own.Status);
        using (var scope = factory.Services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<LeaveRequestService>();
            var row = Assert.Single(await service.MineAsync(studentId));
            requestId = row.RequestId;
            Assert.Equal("PENDING", row.Status);
            Assert.Empty(await service.MineAsync(otherId));
            Assert.Empty(await service.ReviewQueueAsync(outsideId, false));
            Assert.False((await service.ReviewAsync(outsideId,false,requestId,"APPROVED",null)).Success);
            Assert.Single(await service.ReviewQueueAsync(reviewerId,false));
            var facultyLogin = await client.PostAsJsonAsync("/api/AuthApi/login", new LoginRequestDto { RegisterNumberOrEmail = "FAC" + suffix, Password = password });
            Assert.Equal(HttpStatusCode.OK, facultyLogin.StatusCode);
            var facultyToken = await facultyLogin.Content.ReadFromJsonAsync<LoginResponseDto>();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", facultyToken!.Token);
            Assert.Single((await client.GetFromJsonAsync<List<LeaveRequestRow>>("/api/leave-requests/review-queue"))!);
            Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/leave-requests/{requestId}/review", new { decision = "APPROVED", note = "Synthetic approved" })).StatusCode);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
            Assert.Equal("APPROVED", Assert.Single((await client.GetFromJsonAsync<List<LeaveRequestRow>>("/api/leave-requests/mine"))!).Status);
        }
        using (var scope = factory.Services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<LeaveRequestService>();
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            Assert.Equal("APPROVED", Assert.Single(await service.MineAsync(studentId)).Status);
            Assert.False((await service.ReviewAsync(reviewerId,false,requestId,"REJECTED",null)).Success);
            var persisted = await db.LeaveRequests.SingleAsync(x => x.RequestId == requestId);
            Assert.Equal(reviewerId, persisted.ReviewedByUserId);
            Assert.NotNull(persisted.ReviewedAt);
        }

        // Exercise the actual MVC cookie/antiforgery forms with separate browser-like sessions.
        using var studentBrowser = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false, HandleCookies = true });
        using var facultyBrowser = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false, HandleCookies = true });
        async Task<string> Csrf(HttpClient browser, string url)
        {
            var html = await browser.GetStringAsync(url);
            var match = System.Text.RegularExpressions.Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
            Assert.True(match.Success, "Missing antiforgery input on " + url);
            return System.Net.WebUtility.HtmlDecode(match.Groups[1].Value);
        }
        async Task SignIn(HttpClient browser, string identity, string target)
        {
            var csrf = await Csrf(browser, "/Account/Login");
            var response = await browser.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> {
                ["__RequestVerificationToken"] = csrf, ["registerNumberOrEmail"] = identity, ["password"] = password, ["returnUrl"] = target
            }));
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal(target, response.Headers.Location?.OriginalString);
        }
        await SignIn(studentBrowser, "STU" + suffix, "/student/forms");
        await SignIn(facultyBrowser, "FAC" + suffix, "/faculty/requests");
        var studentCsrf = await Csrf(studentBrowser, "/student/forms");
        Assert.Equal(HttpStatusCode.BadRequest, (await studentBrowser.PostAsync("/student/forms", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["formType"] = "BLUE", ["absenceDate"] = date.ToString("yyyy-MM-dd"), ["reason"] = "Missing CSRF"
        }))).StatusCode);
        var submission = await studentBrowser.PostAsync("/student/forms", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["__RequestVerificationToken"] = studentCsrf, ["formType"] = "BLUE", ["absenceDate"] = date.ToString("yyyy-MM-dd"), ["reason"] = "Synthetic MVC request"
        }));
        Assert.Equal(HttpStatusCode.Redirect, submission.StatusCode);
        int mvcId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            mvcId = await db.LeaveRequests.Where(r => r.StudentId == studentId && r.Reason == "Synthetic MVC request").Select(r => r.RequestId).SingleAsync();
        }
        var facultyCsrf = await Csrf(facultyBrowser, "/faculty/requests");
        var reviewed = await facultyBrowser.PostAsync("/faculty/requests/review", new FormUrlEncodedContent(new Dictionary<string,string> {
            ["__RequestVerificationToken"] = facultyCsrf, ["requestId"] = mvcId.ToString(), ["decision"] = "APPROVED", ["note"] = "Synthetic MVC approval"
        }));
        Assert.Equal(HttpStatusCode.Redirect, reviewed.StatusCode);
        var status = await studentBrowser.GetStringAsync("/student/forms/status");
        Assert.Contains("Synthetic MVC approval", status);
        Assert.Contains("APPROVED", status);

        // New Phase 2 workflows: real MySQL, actual MVC reads and authorization boundaries.
        int offeringId, bookId, scheduleId, reportId;
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var svc=scope.ServiceProvider.GetRequiredService<CampusWorkflowService>();
            Assert.True(await svc.AddOfferingAsync("STORE","Synthetic notebook","CI only",15m,1,default));
            offeringId=await db.CampusOfferings.Where(x=>x.Title=="Synthetic notebook").Select(x=>x.Id).SingleAsync();
            var category=new BookCategory{CategoryName="Synthetic books"};var book=new LibraryBook{Title="Synthetic DBMS",Author="Synthetic author",Isbn="CI-BOOK-"+studentId,Category=category,TotalCopies=1,AvailableCopies=1};
            var room=new CampusRoom{BlockId=await db.CafeteriaVendors.Where(x=>x.VendorId==vendorId).Select(x=>x.BlockId).SingleAsync(),RoomNumber="CI-ROOM"};
            var student=await db.Students.FindAsync(studentId);
            var schedule=new FacultyTimetable{FacultyId=reviewerId,Room=room,ClassSection=student!.ClassSection,CourseCode="CI101",CourseName="Synthetic course",DayOfWeek=date.DayOfWeek.ToString().ToUpperInvariant(),PeriodNumber=1,StartTime=TimeSpan.FromHours(9),EndTime=TimeSpan.FromHours(10)};
            db.AddRange(book,schedule);await db.SaveChangesAsync();bookId=book.BookId;scheduleId=schedule.ScheduleId;
            Assert.True(await svc.ReportAsync(studentId,"FOUND","Synthetic umbrella","CI room",default));
            reportId=await db.LostFoundReports.Where(x=>x.StudentId==studentId).Select(x=>x.Id).SingleAsync();
            Assert.Empty((await svc.LostAsync(otherId,default)).Reports);
            Assert.True(await svc.ModerateReportAsync(reportId,true,default));
            Assert.False(await svc.ClaimAsync(studentId,reportId,"Own item",default));
            Assert.True(await svc.ClaimAsync(otherId,reportId,"Synthetic handle",default));
            var claim=await db.LostFoundClaims.SingleAsync(x=>x.ReportId==reportId);
            Assert.True(await svc.ReviewClaimAsync(reviewerId,claim.Id,true,default));
            Assert.False(await svc.ClaimAsync(otherId,reportId,"Duplicate",default));
            Assert.True(await svc.MedicalAsync(studentId,date,"MORNING",default));
            Assert.False(await svc.MedicalAsync(studentId,date,"MORNING",default));
            Assert.Empty(await svc.MedicalMineAsync(otherId,default));
            var medical=Assert.Single(await svc.MedicalMineAsync(studentId,default));
            Assert.True(await svc.ReviewMedicalAsync(reviewerId,medical.Id,true,default));
        }
        async Task<bool> Reserve(int id)
        {
            using var scope=factory.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<CampusWorkflowService>().ReserveAsync(id,"STORE",offeringId,default);
        }
        Assert.Single((await Task.WhenAll(Reserve(studentId),Reserve(otherId))).Where(x=>x));
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var svc=scope.ServiceProvider.GetRequiredService<CampusWorkflowService>();
            Assert.Equal(0,(await db.CampusOfferings.FindAsync(offeringId))!.Remaining);
            var reservation=await db.CampusReservations.SingleAsync(x=>x.OfferingId==offeringId);
            Assert.Empty((await svc.CatalogueAsync(reservation.StudentId==studentId?otherId:studentId,"STORE",default)).Reservations);
            Assert.True(await svc.ReviewReservationAsync(reviewerId,reservation.Id,false,default));
            Assert.Equal(1,(await db.CampusOfferings.FindAsync(offeringId))!.Remaining);
            Assert.False(await svc.ReviewReservationAsync(reviewerId,reservation.Id,true,default));
            Assert.True(await svc.LibraryAsync(studentId,bookId,default));
            Assert.False(await svc.LibraryAsync(otherId,bookId,default));
            var loan=Assert.Single(await svc.LibraryMineAsync(studentId,default));
            Assert.True(await svc.ReviewLibraryAsync(reviewerId,loan.Id,"ISSUE",date.AddDays(7),default));
            Assert.True(await svc.ReviewLibraryAsync(reviewerId,loan.Id,"RETURN",null,default));
            Assert.False(await svc.ReviewLibraryAsync(reviewerId,loan.Id,"RETURN",null,default));
            Assert.True(await svc.LibraryAsync(studentId,bookId,default));
            Assert.Equal(2,(await svc.LibraryMineAsync(studentId,default)).Count);
            var acad=scope.ServiceProvider.GetRequiredService<AcademicRecordsService>();
            Assert.False(await acad.AttendanceAsync(outsideId,scheduleId,studentId,date,true,default));
            Assert.False(await acad.AttendanceAsync(reviewerId,scheduleId,otherId,date,true,default));
            Assert.True(await acad.AttendanceAsync(reviewerId,scheduleId,studentId,date,true,default));
            Assert.True(await acad.AttendanceAsync(reviewerId,scheduleId,studentId,date,false,default));
            Assert.False(await acad.ScoreAsync(reviewerId,scheduleId,otherId,"CI-TERM","CIA1",9,10,default));
            Assert.False(await acad.ScoreAsync(reviewerId,scheduleId,studentId,"CI-TERM","CIA1",11,10,default));
            Assert.True(await acad.ScoreAsync(reviewerId,scheduleId,studentId,"CI-TERM","CIA1",9,10,default));
            Assert.False(Assert.Single((await acad.MineAsync(studentId,default)).Attendance).Present);
            Assert.Equal(9,Assert.Single((await acad.MineAsync(studentId,default)).Scores).Score);
            Assert.Empty((await acad.MineAsync(otherId,default)).Scores);
        }
        foreach(var path in new[]{"/student/bookstore","/student/medical","/student/lostfound","/student/library","/student/attendance","/student/marks","/student/registrations/event","/student/registrations/club"})
            Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync(path)).StatusCode);
        Assert.Contains("CI101",await studentBrowser.GetStringAsync("/student/marks"));
        Assert.Equal(HttpStatusCode.OK,(await facultyBrowser.GetAsync("/faculty/attendance?scheduleId="+scheduleId)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await facultyBrowser.GetAsync("/faculty/marks?scheduleId="+scheduleId)).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/admin/campus-workflows")).StatusCode);

        // Provision project-only staff accounts; verify private document access and academic links.
        int adminId, printId, documentId;
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var accounts=scope.ServiceProvider.GetRequiredService<ProjectAccountsService>();
            Assert.True(await accounts.BootstrapAsync("PROJECT-ADMIN-"+suffix,password,default));
            Assert.False(await accounts.BootstrapAsync("SECOND-ADMIN-"+suffix,password,default));
            adminId=await db.Users.Where(x=>x.RegisterNumber=="PROJECT-ADMIN-"+suffix).Select(x=>x.UserId).SingleAsync();
            Assert.False(await accounts.CreateAsync("ILLEGAL-"+suffix,"Invalid","ADMIN",null,null,1,password,default));
            Assert.True(await accounts.CreateAsync("PRINT-"+suffix,"Synthetic print staff","PRINT_STAFF",null,null,1,password,default));
            printId=await db.Users.Where(x=>x.RegisterNumber=="PRINT-"+suffix).Select(x=>x.UserId).SingleAsync();
            Assert.False(await accounts.CreateAsync("PRINT-"+suffix,"Duplicate","PRINT_STAFF",null,null,1,password,default));
            Assert.False(await accounts.SetActiveAsync(adminId,adminId,false,default));
            var cfg=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{["Printing:Enabled"]="true"}).Build();
            var docs=new ProjectDocumentService(db,cfg);
            using var invalid=new MemoryStream(System.Text.Encoding.ASCII.GetBytes("not a valid document"));
            Assert.False(await docs.SubmitAsync(studentId,new FormFile(invalid,0,invalid.Length,"file","sample.pdf"),1,1,"BW_SINGLE","NONE",default));
            using var stream=new MemoryStream(System.Text.Encoding.ASCII.GetBytes("%PDF-1.4\n% synthetic test bytes only\n%%EOF"));
            Assert.True(await docs.SubmitAsync(studentId,new FormFile(stream,0,stream.Length,"file","sample.pdf"),1,1,"BW_SINGLE","NONE",default));
            using var repeatStream=new MemoryStream(stream.ToArray());
            Assert.False(await docs.SubmitAsync(studentId,new FormFile(repeatStream,0,repeatStream.Length,"file","sample.pdf"),1,1,"BW_SINGLE","NONE",default));
            documentId=Assert.Single(await docs.MineAsync(studentId,default)).Id;
            Assert.Null(await docs.DownloadAsync(otherId,false,documentId,default));
            Assert.NotNull(await docs.DownloadAsync(studentId,false,documentId,default));
            Assert.NotNull(await docs.DownloadAsync(printId,true,documentId,default));
            Assert.False(await docs.ReviewAsync(otherId,documentId,"CANCEL",null,null,false,default));
            Assert.True(await docs.ReviewAsync(printId,documentId,"QUOTE",1,2m,true,default));
            Assert.True(await docs.ReviewAsync(studentId,documentId,"ACCEPT",null,null,false,default));
            Assert.True(await docs.ReviewAsync(printId,documentId,"COMPLETE",null,null,true,default));
            Assert.Null(await docs.DownloadAsync(studentId,false,documentId,default));
            Assert.False(await db.PrintDocuments.AnyAsync(x=>x.JobId==documentId));
            Assert.False(await docs.PublishAsync(outsideId,scheduleId,"Invalid","NOTES","https://christuniversity.in/",default));
            Assert.False(await docs.PublishAsync(reviewerId,scheduleId,"Unsafe","NOTES","https://christuniversity.in.evil.example/",default));
            Assert.True(await docs.PublishAsync(reviewerId,scheduleId,"Synthetic approved resource","NOTES","https://christuniversity.in/",default));
            Assert.Single(await docs.ResourcesAsync(studentId,default));
            Assert.Empty(await docs.ResourcesAsync(otherId,default));
        }
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/student/printing")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/student/resources")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await facultyBrowser.GetAsync("/faculty/resources")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/student/profile")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/student/dashboard")).StatusCode);
        using var adminBrowser=factory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(adminBrowser,"PROJECT-ADMIN-"+suffix,"/admin/users");
        Assert.Equal(HttpStatusCode.OK,(await adminBrowser.GetAsync("/admin/users")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await adminBrowser.GetAsync("/admin/setup")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await adminBrowser.GetAsync("/admin/database-health")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await adminBrowser.GetAsync("/admin/menu")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/admin/menu")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await adminBrowser.GetAsync("/admin/parking/reservations")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/student/parking/reservations")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/admin/database-health")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/admin/parking/reservations")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/hod/analytics")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/faculty/requests")).StatusCode);
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var accounts=scope.ServiceProvider.GetRequiredService<ProjectAccountsService>();
            var dept=await db.Faculties.Where(f=>f.FacultyId==reviewerId).Select(f=>f.DeptId).SingleAsync();
            Assert.True(await accounts.CreateAsync("HOD-"+suffix,"Synthetic HOD","HOD",dept,null,1,password,default));
        }
        using var hodBrowser=factory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(hodBrowser,"HOD-"+suffix,"/hod/dashboard");
        Assert.Equal(HttpStatusCode.OK,(await hodBrowser.GetAsync("/hod/dashboard")).StatusCode);
        var hodHtml=await hodBrowser.GetStringAsync("/hod/analytics");
        Assert.Contains("STU"+suffix,hodHtml);
        Assert.DoesNotContain("OTHER"+suffix,hodHtml);
        Assert.Equal(HttpStatusCode.Redirect,(await hodBrowser.GetAsync("/admin/users")).StatusCode);
        var adminCsrf=await Csrf(adminBrowser,"/admin/users");
        Assert.Equal(HttpStatusCode.Redirect,(await adminBrowser.PostAsync("/admin/users/update",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=adminCsrf,["id"]=studentId.ToString(),["name"]="Synthetic STU updated"
        }))).StatusCode);
        var profileCsrf=await Csrf(studentBrowser,"/student/profile");
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.PostAsync("/student/profile",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=profileCsrf,["phoneNumber"]="1234567890"
        }))).StatusCode);
        using(var scope=factory.Services.CreateScope()){
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var account=await db.Users.FindAsync(studentId);
            Assert.Equal("1234567890",account!.PhoneNumber);Assert.Equal("Synthetic STU updated",account.FullName);
        }
        Assert.Equal(HttpStatusCode.OK,(await adminBrowser.GetAsync("/admin/campus-workflows")).StatusCode);
        using var printBrowser=factory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(printBrowser,"PRINT-"+suffix,"/printing/desk");
        Assert.Equal(HttpStatusCode.OK,(await printBrowser.GetAsync("/printing/desk")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.GetAsync("/printing/desk")).StatusCode);

        int vendorUserId, securityUserId, cartA, cartB;
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var accounts=scope.ServiceProvider.GetRequiredService<ProjectAccountsService>();
            Assert.True(await accounts.CreateAsync("VENDOR-"+suffix,"Synthetic vendor","VENDOR",null,null,1,password,default));
            Assert.True(await accounts.CreateAsync("SECURITY-"+suffix,"Synthetic security","SECURITY_STAFF",null,null,1,password,default));
            Assert.True(await accounts.CreateAsync("MEDICAL-"+suffix,"Synthetic medical staff","MEDICAL_STAFF",null,null,1,password,default));
            vendorUserId=await db.Users.Where(x=>x.RegisterNumber=="VENDOR-"+suffix).Select(x=>x.UserId).SingleAsync();
            securityUserId=await db.Users.Where(x=>x.RegisterNumber=="SECURITY-"+suffix).Select(x=>x.UserId).SingleAsync();
            var a=new CafeteriaItem{VendorId=vendorId,ItemName="Synthetic cart A",Price=7m,CurrentStockQty=4};
            var b=new CafeteriaItem{VendorId=vendorId,ItemName="Synthetic cart B",Price=8m,CurrentStockQty=4};
            db.AddRange(a,b);await db.SaveChangesAsync();cartA=a.ItemId;cartB=b.ItemId;
        }
        var setupCsrf=await Csrf(adminBrowser,"/admin/setup");
        Assert.Equal(HttpStatusCode.Redirect,(await adminBrowser.PostAsync("/admin/setup/assign-vendor",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=setupCsrf,["userId"]=vendorUserId.ToString(),["vendorId"]=vendorId.ToString()
        }))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await adminBrowser.PostAsync("/admin/setup/department",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=setupCsrf,["school"]="Synthetic extra school",["department"]="Synthetic extra department"
        }))).StatusCode);
        var diningCsrf=await Csrf(studentBrowser,"/student/cafeteria?vendorId="+vendorId);
        var checkoutKey=Guid.NewGuid().ToString();
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.PostAsync("/student/cafeteria/order",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=diningCsrf,["requestKey"]=checkoutKey,["vendorId"]=vendorId.ToString(),[$"quantities[{cartA}]"]="2",[$"quantities[{cartB}]"]="1"
        }))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.PostAsync("/student/cafeteria/order",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=diningCsrf,["requestKey"]=checkoutKey,["vendorId"]=vendorId.ToString(),[$"quantities[{cartA}]"]="2",[$"quantities[{cartB}]"]="1"
        }))).StatusCode);
        int cartOrderId;
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            Assert.True(await db.Departments.AnyAsync(x=>x.DeptName=="Synthetic extra department"));
            Assert.True(await db.VendorAssignments.AnyAsync(x=>x.UserId==vendorUserId&&x.VendorId==vendorId));
            var order=await db.CafeteriaOrders.Include(x=>x.OrderItems).SingleAsync(x=>x.UserId==studentId&&x.OrderItems.Any(i=>i.ItemId==cartA));
            Assert.Equal(22m,order.TotalAmount);Assert.Equal("PAY_AT_PICKUP",order.PaymentMode);Assert.Equal(2,order.OrderItems.Count);cartOrderId=order.OrderId;
            var cafeteria=scope.ServiceProvider.GetRequiredService<ICafeteriaService>();
            Assert.False(await cafeteria.UpdateOrderStatusAsync(cartOrderId,"CANCELLED",vendorActor:securityUserId));
            Assert.False(await cafeteria.UpdateOrderStatusAsync(cartOrderId,"CANCELLED",studentActor:otherId));
            Assert.True(await cafeteria.UpdateOrderStatusAsync(cartOrderId,"CANCELLED",vendorActor:vendorUserId));
            Assert.True(await cafeteria.UpdateOrderStatusAsync(cartOrderId,"CANCELLED",vendorActor:vendorUserId));
            Assert.Equal(4,(await db.CafeteriaItems.FindAsync(cartA))!.CurrentStockQty);
            Assert.Equal(4,(await db.CafeteriaItems.FindAsync(cartB))!.CurrentStockQty);
        }
        async Task<bool> RepeatLeave(int owner,string reason,Task start){
            using var scope=factory.Services.CreateScope();
            await start;
            return (await scope.ServiceProvider.GetRequiredService<LeaveRequestService>().SubmitAsync(owner,"BLUE",date,reason)).Success;
        }
        async Task<int> CountLeaveNotices(int owner){
            using var scope=factory.Services.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<UniChristDbContext>().ProjectNotifications.CountAsync(x=>x.UserId==owner&&x.Kind=="LEAVE"&&x.Message=="Leave request: PENDING");
        }
        async Task<bool[]> RaceLeave(int owner,string[] reasons){
            var start=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var tasks=reasons.Select(reason=>RepeatLeave(owner,reason,start.Task)).ToArray();
            start.SetResult(true);
            return await Task.WhenAll(tasks);
        }
        var beforeNotices=await CountLeaveNotices(studentId);
        foreach(var count in new[]{2,5,10,20})
        {
            for(int round=0;round<2;round++){
                var reason=$"Synthetic duplicate leave {suffix} {count} {round}";
                Assert.Single((await RaceLeave(studentId,Enumerable.Repeat(reason,count).ToArray())).Where(ok=>ok));
                Assert.False(await RepeatLeave(studentId,reason,Task.CompletedTask));
                using var scope=factory.Services.CreateScope();
                var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
                Assert.Equal(1,await db.LeaveRequests.CountAsync(x=>x.StudentId==studentId&&x.Reason==reason));
            }
        }
        var distinct=Enumerable.Range(0,5).Select(i=>$"Synthetic distinct leave {suffix} {i}").ToArray();
        Assert.All(await RaceLeave(studentId,distinct),ok=>Assert.True(ok));
        Assert.Equal(beforeNotices+13,await CountLeaveNotices(studentId));
        var sharedReason="Synthetic separate student leave "+suffix;
        var both=await Task.WhenAll(RepeatLeave(studentId,sharedReason,Task.CompletedTask),RepeatLeave(otherId,sharedReason,Task.CompletedTask));
        Assert.All(both,ok=>Assert.True(ok));
        // Concurrent duplicate print submissions must not create duplicate documents or notices.
        async Task<bool> PrintAgain(Task start){
            using var scope=factory.Services.CreateScope();
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var cfg=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{["Printing:Enabled"]="true"}).Build();
            var docs=new ProjectDocumentService(db,cfg);
            using var stream=new MemoryStream(System.Text.Encoding.ASCII.GetBytes("%PDF-1.4\n% concurrent synthetic document\n%%EOF"));
            await start;
            return await docs.SubmitAsync(studentId,new FormFile(stream,0,stream.Length,"file","race.pdf"),1,1,"BW_SINGLE","NONE",default);
        }
        var printStart=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var printTasks=Enumerable.Range(0,5).Select(_=>PrintAgain(printStart.Task)).ToArray();
        printStart.SetResult(true);
        Assert.Single((await Task.WhenAll(printTasks)).Where(ok=>ok));
        using(var scope=factory.Services.CreateScope()){
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            Assert.Equal(1,await db.PrintDocuments.CountAsync(x=>x.Job!.StudentId==studentId));
        }
        using var vendorBrowser=factory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(vendorBrowser,"VENDOR-"+suffix,"/vendor/orders");
        Assert.Equal(HttpStatusCode.OK,(await vendorBrowser.GetAsync("/vendor/orders")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await vendorBrowser.GetAsync("/security/parking")).StatusCode);
        using var securityBrowser=factory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(securityBrowser,"SECURITY-"+suffix,"/security/parking");
        Assert.Equal(HttpStatusCode.OK,(await securityBrowser.GetAsync("/security/parking")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await securityBrowser.GetAsync("/vendor/orders")).StatusCode);

        // Independent host preserves the actual production rate limit while testing a new session.
        await using var sessionFactory=new WebApplicationFactory<Program>().WithWebHostBuilder(builder=>builder.UseEnvironment("Testing"));
        using var sessionBrowser=sessionFactory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(sessionBrowser,"STU"+suffix,"/student/profile");
        using var medicalBrowser=sessionFactory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost"),AllowAutoRedirect=false,HandleCookies=true});
        await SignIn(medicalBrowser,"MEDICAL-"+suffix,"/medical/requests");
        Assert.Equal(HttpStatusCode.OK,(await medicalBrowser.GetAsync("/medical/requests")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await medicalBrowser.GetAsync("/admin/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await sessionBrowser.GetAsync("/medical/requests")).StatusCode);
        // A GET must not end a session; a POST without an antiforgery token must be rejected.
        Assert.Equal(HttpStatusCode.OK,(await sessionBrowser.GetAsync("/Account/Logout")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await sessionBrowser.GetAsync("/student/profile")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,(await sessionBrowser.PostAsync("/Account/LogoutPost",new FormUrlEncodedContent(new Dictionary<string,string>()))).StatusCode);
        var logoutToken=await Csrf(sessionBrowser,"/Account/Logout");
        Assert.Equal(HttpStatusCode.Redirect,(await sessionBrowser.PostAsync("/Account/LogoutPost",new FormUrlEncodedContent(new Dictionary<string,string>{["__RequestVerificationToken"]=logoutToken}))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await sessionBrowser.GetAsync("/student/profile")).StatusCode);
        var loginToken=await Csrf(sessionBrowser,"/Account/Login");
        var wrongWeb=await sessionBrowser.PostAsync("/Account/Login",new FormUrlEncodedContent(new Dictionary<string,string>{
            ["__RequestVerificationToken"]=loginToken,["registerNumberOrEmail"]="STU"+suffix,["password"]="wrong-synthetic-password"
        }));
        Assert.Equal(HttpStatusCode.Unauthorized,wrongWeb.StatusCode);
        Assert.Contains("Invalid project account ID or password.",await wrongWeb.Content.ReadAsStringAsync());
        await SignIn(sessionBrowser,"STU"+suffix,"/student/profile");
        Assert.Contains("1234567890",await sessionBrowser.GetStringAsync("/student/profile"));
        // Phase 3: transactional inbox, read ownership, due reminders and role-scoped live queues.
        long ownNotice, otherNotice;
        using(var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var live=scope.ServiceProvider.GetRequiredService<LiveWorkspaceService>();
            var mine=await live.ReadAsync(studentId,"STUDENT",0,default);
            Assert.True(mine.Unread>0);
            Assert.Contains(mine.Notifications,n=>n.Kind=="LEAVE"&&n.Message.Contains("APPROVED"));
            Assert.Contains(mine.Notifications,n=>n.Kind=="DINING"&&n.Message.Contains("CANCELLED"));
            Assert.Contains(mine.Notifications,n=>n.Kind=="PRINTING"&&n.Message.Contains("COMPLETED"));
            Assert.Contains(mine.Notifications,n=>n.Kind=="ACADEMIC");
            ownNotice=mine.Notifications[0].Id;
            var other=await live.ReadAsync(otherId,"STUDENT",0,default);
            otherNotice=Assert.Single(other.Notifications.Where(n=>n.Kind=="LOST_FOUND"&&n.Message.Contains("APPROVED"))).Id;
            Assert.DoesNotContain(mine.Notifications,n=>n.Id==otherNotice);
            Assert.False(await live.MarkReadAsync(studentId,otherNotice,default));
            Assert.True(await live.MarkReadAsync(studentId,ownNotice,default));
            Assert.Equal(mine.Unread-1,(await live.ReadAsync(studentId,"STUDENT",0,default)).Unread);
            var originalCount=await db.ProjectNotifications.CountAsync();
            await using(var tx=await db.Database.BeginTransactionAsync())
            {
                var row=await db.CafeteriaOrders.FindAsync(cartOrderId);
                row!.OrderStatus="PREPARING";await db.SaveChangesAsync();
                Assert.Equal(originalCount+1,await db.ProjectNotifications.CountAsync());
                await tx.RollbackAsync();
            }
            db.ChangeTracker.Clear();
            Assert.Equal(originalCount,await db.ProjectNotifications.CountAsync());
            Assert.Equal("CANCELLED",(await db.CafeteriaOrders.FindAsync(cartOrderId))!.OrderStatus);
            var loan=await db.LibraryRequests.Where(x=>x.StudentId==studentId&&x.Status=="PENDING").FirstAsync();
            loan.Status="ISSUED";loan.DueDate=date.AddDays(2);await db.SaveChangesAsync();
            var reminders=scope.ServiceProvider.GetRequiredService<Phase3Maintenance>();
            await reminders.CreateDueRemindersAsync(date,default);
            await reminders.CreateDueRemindersAsync(date,default);
            Assert.Single(await db.ProjectNotifications.Where(x=>x.UserId==studentId&&x.Kind=="LIBRARY_DUE").ToListAsync());
            await reminders.CreateDueRemindersAsync(date.AddDays(3),default);
            Assert.Equal(2,await db.ProjectNotifications.CountAsync(x=>x.UserId==studentId&&x.Kind=="LIBRARY_DUE"));
            var vendorLive=await live.ReadAsync(vendorUserId,"VENDOR",0,default);
            Assert.Contains(vendorLive.Metrics,m=>m.Label=="Orders awaiting preparation");
            Assert.DoesNotContain(vendorLive.Metrics,m=>m.Path.StartsWith("/student/"));
            var unauthorizedVendor=await live.ReadAsync(securityUserId,"VENDOR",0,default);
            Assert.All(unauthorizedVendor.Metrics,m=>Assert.Equal(0,m.Count));
            var outsideLive=await live.ReadAsync(outsideId,"FACULTY",0,default);
            // The new separate-student concurrency fixture belongs to the outside department.
            // Verify it can see exactly its own pending request, never the primary student's 14.
            Assert.Equal(1,Assert.Single(outsideLive.Metrics.Where(m=>m.Label=="Leave requests awaiting review")).Count);
            Assert.All(outsideLive.Metrics.Where(m=>m.Label!="Leave requests awaiting review"),m=>Assert.Equal(0,m.Count));
            var outsideQueue=await scope.ServiceProvider.GetRequiredService<LeaveRequestService>().ReviewQueueAsync(outsideId,false);
            Assert.Equal(sharedReason,Assert.Single(outsideQueue).Reason);
        }
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/notifications")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await studentBrowser.GetAsync("/notifications/feed")).StatusCode);
        var feed=await studentBrowser.GetFromJsonAsync<LiveWorkspace>("/notifications/feed");
        Assert.NotNull(feed);Assert.DoesNotContain(feed!.Notifications,n=>n.Id==otherNotice);
        Assert.Equal(HttpStatusCode.BadRequest,(await studentBrowser.PostAsync("/notifications/read",new FormUrlEncodedContent(new Dictionary<string,string>{["id"]=ownNotice.ToString()}))).StatusCode);
        var notifyCsrf=await Csrf(studentBrowser,"/notifications");
        Assert.Equal(HttpStatusCode.NotFound,(await studentBrowser.PostAsync("/notifications/read",new FormUrlEncodedContent(new Dictionary<string,string>{["id"]=otherNotice.ToString(),["__RequestVerificationToken"]=notifyCsrf}))).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect,(await studentBrowser.PostAsync("/notifications/read-through",new FormUrlEncodedContent(new Dictionary<string,string>{["through"]=feed.Notifications.Max(n=>n.Id).ToString(),["__RequestVerificationToken"]=notifyCsrf}))).StatusCode);
        Assert.Equal(0,(await studentBrowser.GetFromJsonAsync<LiveWorkspace>("/notifications/feed"))!.Unread);
        Assert.Equal(HttpStatusCode.OK,(await vendorBrowser.GetAsync("/notifications")).StatusCode);
        Assert.Equal(HttpStatusCode.OK,(await client.GetAsync("/api/notifications")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await client.PostAsync("/api/notifications/"+otherNotice+"/read",null)).StatusCode);

        // Previously issued credentials must stop authorizing immediately after deactivation or role change.
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
            var student = await db.Users.FindAsync(studentId);
            student!.IsActive = false;
            var reviewer = await db.Users.FindAsync(reviewerId);
            reviewer!.RoleId = await db.Roles.Where(r => r.RoleName == "STUDENT").Select(r => r.RoleId).SingleAsync();
            await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/CafeteriaApi/orders/" + studentId)).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await studentBrowser.GetAsync("/student/forms")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await facultyBrowser.GetAsync("/faculty/requests")).StatusCode);
    }
}
