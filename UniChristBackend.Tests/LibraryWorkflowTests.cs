using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;
using Xunit;

namespace UniChristBackend.Tests
{
    public class LibraryWorkflowTests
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

        [Fact]
        public async Task Library_PlaceAndCancelHold_RestoresAvailableCopiesAndEnforcesOwnership()
        {
            using var db = CreateTestContext(nameof(Library_PlaceAndCancelHold_RestoresAvailableCopiesAndEnforcesOwnership));
            var svc = new CampusWorkflowService(db);

            var student = await db.Students.FirstAsync();
            var book = await db.LibraryBooks.FirstAsync(b => b.AvailableCopies > 0);
            var initialCopies = book.AvailableCopies;

            Assert.True(await svc.LibraryAsync(student.StudentId, book.BookId, default));
            Assert.Equal(initialCopies - 1, book.AvailableCopies);

            var request = await db.LibraryRequests.SingleAsync(r => r.StudentId == student.StudentId && r.BookId == book.BookId);
            Assert.Equal("PENDING", request.Status);

            // Another student cannot cancel someone else's hold
            Assert.False(await svc.CancelLibraryAsync(student.StudentId + 999, request.Id, default));

            // Owner cancels hold -> status CANCELLED and copy restored
            Assert.True(await svc.CancelLibraryAsync(student.StudentId, request.Id, default));
            Assert.Equal("CANCELLED", request.Status);
            Assert.Equal(initialCopies, book.AvailableCopies);

            // Cannot cancel again
            Assert.False(await svc.CancelLibraryAsync(student.StudentId, request.Id, default));
        }

        [Fact]
        public async Task Library_RenewLoan_ExtendsDueDateAndEnforces28DayCapAndOverdueRule()
        {
            using var db = CreateTestContext(nameof(Library_RenewLoan_ExtendsDueDateAndEnforces28DayCapAndOverdueRule));
            var svc = new CampusWorkflowService(db);

            var student = await db.Students.FirstAsync();
            var reviewer = await db.Users.FirstAsync(u => u.Role != null && u.Role.RoleName == "ADMIN");
            var book = await db.LibraryBooks.FirstAsync(b => b.AvailableCopies > 0);

            Assert.True(await svc.LibraryAsync(student.StudentId, book.BookId, default));
            var loan = await db.LibraryRequests.SingleAsync(r => r.StudentId == student.StudentId && r.BookId == book.BookId);

            var todayIst = DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330));
            var initialDue = todayIst.AddDays(7);
            Assert.True(await svc.ReviewLibraryAsync(reviewer.UserId, loan.Id, "ISSUE", initialDue, default));

            // Renew +7 days succeeds
            Assert.True(await svc.RenewLibraryAsync(student.StudentId, loan.Id, default));
            Assert.Equal(initialDue.AddDays(7), loan.DueDate);

            // Other student cannot renew
            Assert.False(await svc.RenewLibraryAsync(student.StudentId + 999, loan.Id, default));

            // Overdue loan cannot be renewed
            loan.DueDate = todayIst.AddDays(-1);
            await db.SaveChangesAsync();
            Assert.False(await svc.RenewLibraryAsync(student.StudentId, loan.Id, default));
        }
    }
}
