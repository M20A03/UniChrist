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
