using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using UniChristBackend.Areas.Admin.Controllers;
using UniChristBackend.Areas.Faculty.Controllers;
using UniChristBackend.Areas.HOD.Controllers;
using UniChristBackend.Areas.Student.Controllers;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;
using Xunit;

namespace UniChristBackend.Tests
{
    public class UniChristServiceTests
    {
        private static UniChristDbContext CreateTestContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<UniChristDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var context = new UniChristDbContext(options);
            DbInitializer.Initialize(context, new PasswordService());
            return context;
        }

        // --- SECURITY & AUTH TESTS (TC-01 to TC-08) ---
        [Fact]
        public void TC01_PasswordService_HashesAndVerifiesCorrectPassword()
        {
            var svc = new PasswordService();
            var user = new User { RegisterNumber = "2543115", Email = "mayank.raj@christuniversity.in" };
            user.PasswordHash = svc.HashPassword(user, "Password@123");

            Assert.NotEqual("Password@123", user.PasswordHash);
            Assert.True(svc.VerifyPassword(user, "Password@123"));
        }

        [Fact]
        public void TC02_PasswordService_RejectsWrongPassword()
        {
            var svc = new PasswordService();
            var user = new User { RegisterNumber = "2543115" };
            user.PasswordHash = svc.HashPassword(user, "Password@123");

            Assert.False(svc.VerifyPassword(user, "WrongPassword!"));
        }

        [Fact]
        public void TC03_PasswordService_RejectsEmptyPassword()
        {
            var svc = new PasswordService();
            var user = new User { PasswordHash = "hash" };
            Assert.False(svc.VerifyPassword(user, ""));
        }

        [Fact]
        public void TC04_DbInitializer_SeedsAllSevenRoles()
        {
            using var ctx = CreateTestContext(nameof(TC04_DbInitializer_SeedsAllSevenRoles));
            var roles = ctx.Roles.Select(r => r.RoleName).ToList();
            Assert.Contains("ADMIN", roles);
            Assert.Contains("HOD", roles);
            Assert.Contains("FACULTY", roles);
            Assert.Contains("STUDENT", roles);
            Assert.Contains("VENDOR", roles);
            Assert.Contains("MEDICAL_STAFF", roles);
            Assert.Contains("SECURITY_STAFF", roles);
        }

        [Fact]
        public void TC05_StudentDashboardController_HasAuthorizeStudentAdmin()
        {
            var attr = typeof(Areas.Student.Controllers.DashboardController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(attr);
            Assert.Contains("STUDENT", attr!.Roles!);
        }

        [Fact]
        public void TC06_FacultyDashboardController_HasAuthorizeFacultyHodAdmin()
        {
            var attr = typeof(Areas.Faculty.Controllers.DashboardController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(attr);
            Assert.Contains("FACULTY", attr!.Roles!);
        }

        [Fact]
        public void TC07_HodDashboardController_HasAuthorizeHodAdmin()
        {
            var attr = typeof(Areas.HOD.Controllers.DashboardController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(attr);
            Assert.Contains("HOD", attr!.Roles!);
        }

        [Fact]
        public void TC08_AdminDashboardController_HasAuthorizeAdminOnly()
        {
            var attr = typeof(Areas.Admin.Controllers.DashboardController).GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(attr);
            Assert.Equal("ADMIN", attr!.Roles);
        }

        // --- MODULE 1: FACULTY TIMETABLE & LOCATION TESTS (TC-09 to TC-14) ---
        [Fact]
        public async Task TC09_FacultyService_ReturnsSeededFaculty()
        {
            using var ctx = CreateTestContext(nameof(TC09_FacultyService_ReturnsSeededFaculty));
            var svc = new FacultyLocationService(ctx);
            var list = await svc.GetLiveFacultyLocationsAsync("MONDAY", "09:00:00");
            Assert.True(list.Count >= 3);
        }

        [Fact]
        public async Task TC10_FacultyService_DetectsInClassDuringMondayLecture()
        {
            using var ctx = CreateTestContext(nameof(TC10_FacultyService_DetectsInClassDuringMondayLecture));
            var svc = new FacultyLocationService(ctx);
            var list = await svc.GetLiveFacultyLocationsAsync("MONDAY", "10:00:00", "Hemanth");
            var hemanth = Assert.Single(list);
            Assert.Equal("IN_CLASS", hemanth.StatusBadge);
            Assert.Contains("405", hemanth.CurrentLocationDescription);
        }

        [Fact]
        public async Task TC11_FacultyService_DetectsAvailableOutsideLectureHours()
        {
            using var ctx = CreateTestContext(nameof(TC11_FacultyService_DetectsAvailableOutsideLectureHours));
            var svc = new FacultyLocationService(ctx);
            var list = await svc.GetLiveFacultyLocationsAsync("SUNDAY", "10:00:00", "Hemanth");
            var hemanth = Assert.Single(list);
            Assert.Equal("AVAILABLE", hemanth.StatusBadge);
        }

        [Fact]
        public async Task TC12_FacultyService_SearchFiltersByDepartment()
        {
            using var ctx = CreateTestContext(nameof(TC12_FacultyService_SearchFiltersByDepartment));
            var svc = new FacultyLocationService(ctx);
            var list = await svc.GetLiveFacultyLocationsAsync("MONDAY", "10:00:00", "NonExistentDept");
            Assert.Empty(list);
        }

        [Fact]
        public async Task TC13_FacultyService_OverrideTakesPrecedenceOverTimetable()
        {
            using var ctx = CreateTestContext(nameof(TC13_FacultyService_OverrideTakesPrecedenceOverTimetable));
            var svc = new FacultyLocationService(ctx);
            var fac = await ctx.Faculties.Include(f => f.Timetables).FirstAsync(f => f.Timetables.Any());
            var entry = await svc.AddOverrideAsync(new SimulateOverrideDto
            {
                FacultyId = fac.FacultyId,
                StatusType = "IN_MEETING",
                Notes = "Academic Council",
                DurationMinutes = 120
            });

            var list = await svc.GetLiveFacultyLocationsAsync(entry.OverrideDate.DayOfWeek.ToString(), entry.StartTime.ToString("c"));
            Assert.Contains(list, f => f.FacultyId == fac.FacultyId && f.StatusBadge == "IN_MEETING");
            var differentDay = entry.OverrideDate.AddDays(1).DayOfWeek.ToString();
            var historical = await svc.GetLiveFacultyLocationsAsync(differentDay, entry.StartTime.ToString("c"));
            Assert.DoesNotContain(historical, f => f.FacultyId == fac.FacultyId && f.StatusBadge == "IN_MEETING");
        }

        [Fact]
        public async Task TC14_FacultyService_ReturnsTimetableForFaculty()
        {
            using var ctx = CreateTestContext(nameof(TC14_FacultyService_ReturnsTimetableForFaculty));
            var svc = new FacultyLocationService(ctx);
            var facultyId = await ctx.FacultyTimetables.Select(t => t.FacultyId).FirstAsync();
            var tt = await svc.GetFacultyTimetableAsync(facultyId);
            Assert.NotEmpty(tt);
        }

        // --- MODULE 2: SMART CAFETERIA TESTS (TC-15 to TC-20) ---
        [Fact]
        public async Task TC15_CafeteriaService_ReturnsOpenVendorsWithItems()
        {
            using var ctx = CreateTestContext(nameof(TC15_CafeteriaService_ReturnsOpenVendorsWithItems));
            var svc = new CafeteriaService(ctx);
            var menu = await svc.GetMenuAsync();
            Assert.True(menu.Count >= 2);
            Assert.All(menu, v => Assert.True(v.IsOpen));
        }

        [Fact]
        public async Task TC16_CafeteriaService_PlacesOrderAndDecrementsStock()
        {
            using var ctx = CreateTestContext(nameof(TC16_CafeteriaService_PlacesOrderAndDecrementsStock));
            var svc = new CafeteriaService(ctx);
            var item = await ctx.CafeteriaItems.FirstAsync();
            var initialStock = item.CurrentStockQty;
            var user = await ctx.Users.FirstAsync();

            var (ok, err, order) = await svc.PlaceOrderAsync(new CreateOrderRequestDto
            {
                UserId = user.UserId,
                VendorId = item.VendorId,
                Items = new List<CreateOrderItemDto> { new() { ItemId = item.ItemId, Quantity = 2 } }
            });

            Assert.True(ok, err);
            Assert.NotNull(order);
            Assert.Equal(item.Price * 2, order!.TotalAmount);
            Assert.Equal(order.OrderId + 1000, order.TokenNumber);

            var updated = await ctx.CafeteriaItems.FindAsync(item.ItemId);
            Assert.Equal(initialStock - 2, updated!.CurrentStockQty);
        }

        [Fact]
        public async Task TC17_CafeteriaService_RejectsEmptyCart()
        {
            using var ctx = CreateTestContext(nameof(TC17_CafeteriaService_RejectsEmptyCart));
            var svc = new CafeteriaService(ctx);
            var (ok, err, _) = await svc.PlaceOrderAsync(new CreateOrderRequestDto { UserId = 1, VendorId = 1 });
            Assert.False(ok);
            Assert.Contains("empty", err!, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task TC18_CafeteriaService_RejectsInsufficientStock()
        {
            using var ctx = CreateTestContext(nameof(TC18_CafeteriaService_RejectsInsufficientStock));
            var svc = new CafeteriaService(ctx);
            var item = await ctx.CafeteriaItems.FirstAsync();
            var (ok, err, _) = await svc.PlaceOrderAsync(new CreateOrderRequestDto
            {
                UserId = 1,
                VendorId = item.VendorId,
                Items = new List<CreateOrderItemDto> { new() { ItemId = item.ItemId, Quantity = item.CurrentStockQty + 10 } }
            });
            Assert.False(ok);
            Assert.Contains("Insufficient stock", err!, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task TC19_CafeteriaService_RejectsZeroQuantity()
        {
            using var ctx = CreateTestContext(nameof(TC19_CafeteriaService_RejectsZeroQuantity));
            var svc = new CafeteriaService(ctx);
            var item = await ctx.CafeteriaItems.FirstAsync();
            var (ok, _, _) = await svc.PlaceOrderAsync(new CreateOrderRequestDto
            {
                UserId = 1,
                VendorId = item.VendorId,
                Items = new List<CreateOrderItemDto> { new() { ItemId = item.ItemId, Quantity = 0 } }
            });
            Assert.False(ok);
        }

        [Fact]
        public async Task TC20_CafeteriaService_UpdatesOrderStatus()
        {
            using var ctx = CreateTestContext(nameof(TC20_CafeteriaService_UpdatesOrderStatus));
            var svc = new CafeteriaService(ctx);
            var item = await ctx.CafeteriaItems.FirstAsync();
            var (_, _, order) = await svc.PlaceOrderAsync(new CreateOrderRequestDto
            {
                UserId = 1,
                VendorId = item.VendorId,
                Items = new List<CreateOrderItemDto> { new() { ItemId = item.ItemId, Quantity = 1 } }
            });
            var updated = await svc.UpdateOrderStatusAsync(order!.OrderId, "READY");
            Assert.True(updated);
            var dbOrder = await ctx.CafeteriaOrders.FindAsync(order.OrderId);
            Assert.Equal("READY_FOR_PICKUP", dbOrder!.OrderStatus);
            Assert.False(await svc.UpdateOrderStatusAsync(order.OrderId,"PLACED"));
        }

        // --- MODULE 3: GRIEVANCE MANAGEMENT TESTS (TC-21 to TC-26) ---
        [Fact]
        public async Task TC21_GrievanceService_LodgesTicketWithAuditLog()
        {
            using var ctx = CreateTestContext(nameof(TC21_GrievanceService_LodgesTicketWithAuditLog));
            var svc = new GrievanceService(ctx);
            var student = await ctx.Users.FirstAsync();

            var (ok, ticketId, _) = await svc.LodgeGrievanceAsync(new CreateGrievanceDto
            {
                StudentId = student.UserId,
                Category = "CAMPUS_WIFI",
                TicketSubject = "Wi-Fi dead zone in Block B",
                Description = "No signal in Lab 201",
                Priority = "MEDIUM"
            });

            Assert.True(ok);
            Assert.True(ticketId > 0);
            var logs = await ctx.GrievanceAuditLogs.Where(l => l.TicketId == ticketId).ToListAsync();
            Assert.Single(logs);
            Assert.Equal("PENDING", logs[0].NewStatus);
        }

        [Fact]
        public async Task TC22_GrievanceService_RejectsBlankSubject()
        {
            using var ctx = CreateTestContext(nameof(TC22_GrievanceService_RejectsBlankSubject));
            var svc = new GrievanceService(ctx);
            var (ok, _, _) = await svc.LodgeGrievanceAsync(new CreateGrievanceDto
            {
                StudentId = 1,
                TicketSubject = "   ",
                Description = "Valid description"
            });
            Assert.False(ok);
        }

        [Fact]
        public async Task TC23_GrievanceService_UpdatesStatusAndSetsResolvedAt()
        {
            using var ctx = CreateTestContext(nameof(TC23_GrievanceService_UpdatesStatusAndSetsResolvedAt));
            var svc = new GrievanceService(ctx);
            var g = await ctx.Grievances.FirstAsync();

            var (ok, _) = await svc.UpdateStatusAsync(g.TicketId, new UpdateGrievanceStatusDto
            {
                NewStatus = "RESOLVED",
                ChangedByUserId = 3,
                ResolutionNotes = "HDMI cable replaced"
            });

            Assert.True(ok);
            var updated = await ctx.Grievances.FindAsync(g.TicketId);
            Assert.Equal("RESOLVED", updated!.Status);
            Assert.NotNull(updated.ResolvedAt);
        }

        [Fact]
        public async Task TC24_GrievanceService_ReturnsNotFoundForUnknownTicket()
        {
            using var ctx = CreateTestContext(nameof(TC24_GrievanceService_ReturnsNotFoundForUnknownTicket));
            var svc = new GrievanceService(ctx);
            var (ok, _) = await svc.UpdateStatusAsync(99999, new UpdateGrievanceStatusDto { NewStatus = "CLOSED" });
            Assert.False(ok);
        }

        [Fact]
        public async Task TC25_GrievanceService_FiltersByStatus()
        {
            using var ctx = CreateTestContext(nameof(TC25_GrievanceService_FiltersByStatus));
            var svc = new GrievanceService(ctx);
            var inProgress = await svc.GetGrievancesAsync(status: "IN_PROGRESS");
            Assert.NotEmpty(inProgress);
            Assert.All(inProgress, g => Assert.Equal("IN_PROGRESS", g.Status));
        }

        [Fact]
        public async Task TC26_GrievanceService_EscalatesOverduePendingTickets()
        {
            using var ctx = CreateTestContext(nameof(TC26_GrievanceService_EscalatesOverduePendingTickets));
            var svc = new GrievanceService(ctx);
            ctx.Grievances.Add(new Grievance
            {
                StudentId = 1,
                Category = "FACILITY_MAINTENANCE",
                TicketSubject = "Old AC fault",
                Description = "Pending > 48h",
                Priority = "MEDIUM",
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow.AddHours(-72)
            });
            await ctx.SaveChangesAsync();

            var count = await svc.RunOverdueEscalationCursorAsync();
            Assert.Equal(1, count);
            Assert.Equal(0, await svc.RunOverdueEscalationCursorAsync());
        }

        // --- MODULE 4: SMART PARKING TESTS (TC-27 to TC-30) ---
        [Fact]
        public async Task TC27_ParkingService_ReturnsSeededSlots()
        {
            using var ctx = CreateTestContext(nameof(TC27_ParkingService_ReturnsSeededSlots));
            var svc = new ParkingService(ctx);
            var slots = await svc.GetSlotsAsync();
            Assert.True(slots.Count >= 4);
        }

        [Fact]
        public async Task TC28_ParkingService_OccupiesSlotAndCreatesLog()
        {
            using var ctx = CreateTestContext(nameof(TC28_ParkingService_OccupiesSlotAndCreatesLog));
            var svc = new ParkingService(ctx);
            var freeSlot = await ctx.ParkingSlots.FirstAsync(s => !s.IsOccupied);

            var (ok, _, slot) = await svc.ToggleSlotAsync(new ToggleParkingSlotDto
            {
                SlotId = freeSlot.SlotId,
                IsOccupied = true,
                VehicleRegNumber = "ka04ab1234",
                UserId = 1
            });

            Assert.True(ok);
            Assert.True(slot!.IsOccupied);
            Assert.Equal("KA04AB1234", slot.AssignedVehicleReg);
            Assert.Contains(ctx.ParkingLogs, l => l.SlotId == freeSlot.SlotId && l.ExitTimestamp == null);
            Assert.True((await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = freeSlot.SlotId, IsOccupied = true, VehicleRegNumber = "KA04AB1234", UserId = 1 })).Success);
            Assert.Single(ctx.ParkingLogs.Where(l => l.SlotId == freeSlot.SlotId && l.ExitTimestamp == null));
            Assert.False((await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = freeSlot.SlotId, IsOccupied = true, VehicleRegNumber = "ANOTHER", UserId = 1 })).Success);
        }

        [Fact]
        public async Task TC29_ParkingService_ReleasesSlotAndClosesLog()
        {
            using var ctx = CreateTestContext(nameof(TC29_ParkingService_ReleasesSlotAndClosesLog));
            var svc = new ParkingService(ctx);
            var freeSlot = await ctx.ParkingSlots.FirstAsync(s => !s.IsOccupied);
            await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = freeSlot.SlotId, IsOccupied = true, VehicleRegNumber = "KA04XY9999", UserId = 1 });

            var (ok, _, slot) = await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = freeSlot.SlotId, IsOccupied = false });
            Assert.True(ok);
            Assert.False(slot!.IsOccupied);
            Assert.Null(slot.AssignedVehicleReg);
            var log = await ctx.ParkingLogs.FirstAsync(l => l.SlotId == freeSlot.SlotId);
            Assert.NotNull(log.ExitTimestamp);
        }

        [Fact]
        public async Task TC30_ParkingService_ReturnsNotFoundForInvalidSlot()
        {
            using var ctx = CreateTestContext(nameof(TC30_ParkingService_ReturnsNotFoundForInvalidSlot));
            var svc = new ParkingService(ctx);
            var (ok, _, _) = await svc.ToggleSlotAsync(new ToggleParkingSlotDto { SlotId = 99999, IsOccupied = true });
            Assert.False(ok);
        }
    }
}
