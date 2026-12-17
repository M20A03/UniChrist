using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
using UniChristBackend.Services;
using Xunit;

namespace UniChristBackend.Tests;

public sealed class AcademicRecordsBatchTests
{
    private static UniChristDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<UniChristDbContext>()
            .UseInMemoryDatabase("attendance-batch-" + Guid.NewGuid().ToString("N"))
            .Options;
        var db = new UniChristDbContext(options);
        DbInitializer.Initialize(db, new PasswordService());
        return db;
    }

    private static async Task<(FacultyTimetable Slot, List<Student> Students)> FindAssignedRoster(UniChristDbContext db)
    {
        foreach (var slot in await db.FacultyTimetables.OrderBy(x => x.ScheduleId).ToListAsync())
        {
            var faculty = await db.Faculties.SingleAsync(x => x.FacultyId == slot.FacultyId);
            var students = await db.Students
                .Where(x => x.DeptId == faculty.DeptId && x.ClassSection == slot.ClassSection)
                .OrderBy(x => x.StudentId)
                .ToListAsync();
            if (students.Count >= 2) return (slot, students);
        }
        throw new InvalidOperationException("The isolated seed must include an assigned faculty roster with at least two students.");
    }

    private static DateOnly MostRecentSessionDate(string dayName)
    {
        var day = Enum.Parse<DayOfWeek>(dayName, ignoreCase: true);
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330));
        var daysBack = ((int)today.DayOfWeek - (int)day + 7) % 7;
        return today.AddDays(-daysBack);
    }

    [Fact]
    public async Task AttendanceBatch_SavesOnlyExplicitStates_AndClearsAnExistingEntry()
    {
        await using var db = CreateContext();
        var (slot, students) = await FindAssignedRoster(db);
        var date = MostRecentSessionDate(slot.DayOfWeek);
        var service = new AcademicRecordsService(db);
        var entries = students.Select((student, index) => new AttendanceBatchEntryInput
        {
            StudentId = student.StudentId,
            Status = index == 0 ? "present" : "unmarked"
        }).ToList();

        Assert.True(await service.AttendanceBatchAsync(slot.FacultyId, slot.ScheduleId, date, entries, default));
        var saved = await db.AttendanceEntries.Where(x => x.ScheduleId == slot.ScheduleId && x.SessionDate == date).ToListAsync();
        Assert.Single(saved);
        Assert.Equal(students[0].StudentId, saved[0].StudentId);
        Assert.True(saved[0].Present);

        entries[0].Status = "absent";
        entries[1].Status = "present";
        Assert.True(await service.AttendanceBatchAsync(slot.FacultyId, slot.ScheduleId, date, entries, default));
        saved = await db.AttendanceEntries.Where(x => x.ScheduleId == slot.ScheduleId && x.SessionDate == date).ToListAsync();
        Assert.Equal(2, saved.Count);
        Assert.False(saved.Single(x => x.StudentId == students[0].StudentId).Present);
        Assert.True(saved.Single(x => x.StudentId == students[1].StudentId).Present);

        entries[0].Status = "unmarked";
        Assert.True(await service.AttendanceBatchAsync(slot.FacultyId, slot.ScheduleId, date, entries, default));
        saved = await db.AttendanceEntries.Where(x => x.ScheduleId == slot.ScheduleId && x.SessionDate == date).ToListAsync();
        Assert.Single(saved);
        Assert.Equal(students[1].StudentId, saved[0].StudentId);
        Assert.True(saved[0].Present);
    }

    [Fact]
    public async Task AttendanceBatch_RejectsIncompleteDuplicateAndOutOfRosterPayloadsAtomically()
    {
        await using var db = CreateContext();
        var (slot, students) = await FindAssignedRoster(db);
        var date = MostRecentSessionDate(slot.DayOfWeek);
        var service = new AcademicRecordsService(db);
        var entries = students.Select(student => new AttendanceBatchEntryInput
        {
            StudentId = student.StudentId,
            Status = "present"
        }).ToList();

        Assert.False(await service.AttendanceBatchAsync(slot.FacultyId, slot.ScheduleId, date, entries.Take(entries.Count - 1).ToList(), default));
        Assert.Empty(await db.AttendanceEntries.Where(x => x.ScheduleId == slot.ScheduleId && x.SessionDate == date).ToListAsync());

        var duplicate = entries.ToList();
        duplicate[1].StudentId = duplicate[0].StudentId;
        Assert.False(await service.AttendanceBatchAsync(slot.FacultyId, slot.ScheduleId, date, duplicate, default));
        Assert.Empty(await db.AttendanceEntries.Where(x => x.ScheduleId == slot.ScheduleId && x.SessionDate == date).ToListAsync());

        var outsider = entries.ToList();
        outsider[0].StudentId = int.MaxValue;
        Assert.False(await service.AttendanceBatchAsync(slot.FacultyId, slot.ScheduleId, date, outsider, default));
        Assert.Empty(await db.AttendanceEntries.Where(x => x.ScheduleId == slot.ScheduleId && x.SessionDate == date).ToListAsync());
    }
}
