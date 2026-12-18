using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;

public sealed class AcademicRecordsService(UniChristDbContext db)
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330));
    private IQueryable<FacultyTimetable> Assigned(int actor) => db.FacultyTimetables.Where(x => x.FacultyId == actor && x.Faculty!.User!.IsActive);
    private IQueryable<Student> Roster(FacultyTimetable slot) => db.Students.Where(s => s.User!.IsActive && s.ClassSection == slot.ClassSection &&
        db.Faculties.Any(f => f.FacultyId == slot.FacultyId && f.DeptId == s.DeptId));
    public Task<AcademicWorkspace> WorkspaceAsync(int actor, int? scheduleId, CancellationToken ct) =>
        WorkspaceAsync(actor, scheduleId, null, null, null, ct);

    public Task<AcademicWorkspace> WorkspaceAsync(int actor, int? scheduleId, DateOnly? attendanceDate, CancellationToken ct) =>
        WorkspaceAsync(actor, scheduleId, attendanceDate, null, null, ct);

    public async Task<AcademicWorkspace> WorkspaceAsync(int actor, int? scheduleId, DateOnly? attendanceDate, string? term, string? assessment, CancellationToken ct)
    {
        var schedules = await Assigned(actor).AsNoTracking().OrderBy(x => x.CourseCode).ThenBy(x => x.DayOfWeek).ThenBy(x => x.PeriodNumber).ToListAsync(ct);
        var selected = schedules.FirstOrDefault(x => x.ScheduleId == scheduleId);
        if (selected == null) return new(schedules, [], [], [], null);
        var students = await Roster(selected).AsNoTracking().OrderBy(x => x.User!.RegisterNumber).Select(x => new AcademicStudent(x.StudentId,x.User!.FullName,x.User.RegisterNumber)).Take(200).ToListAsync(ct);
        var ids = students.Select(x => x.Id).ToArray();
        var attendanceQuery = db.AttendanceEntries.AsNoTracking().Where(x => x.ScheduleId == selected.ScheduleId && ids.Contains(x.StudentId));
        if (attendanceDate.HasValue) attendanceQuery = attendanceQuery.Where(x => x.SessionDate == attendanceDate.Value);
        var attendance = await attendanceQuery.OrderByDescending(x=>x.SessionDate).Take(500).ToListAsync(ct);
        var scoreQuery = db.AssessmentScores.AsNoTracking()
            .Where(x => x.FacultyId == actor && x.CourseCode == selected.CourseCode && ids.Contains(x.StudentId));
        if (!string.IsNullOrWhiteSpace(term)) scoreQuery = scoreQuery.Where(x => x.Term == term.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(assessment)) scoreQuery = scoreQuery.Where(x => x.Assessment == assessment.Trim().ToUpperInvariant());
        var scores = await scoreQuery.OrderByDescending(x => x.UpdatedAt).Take(500).ToListAsync(ct);
        return new(schedules,students,attendance,scores,selected.ScheduleId);
    }
    public async Task<StudentAcademicRecords> MineAsync(int student, CancellationToken ct)
    {
        return new(await db.AttendanceEntries.AsNoTracking().Include(x=>x.Schedule).Where(x=>x.StudentId==student).OrderByDescending(x=>x.SessionDate).Take(500).ToListAsync(ct),
            await db.AssessmentScores.AsNoTracking().Where(x=>x.StudentId==student).OrderByDescending(x=>x.UpdatedAt).Take(200).ToListAsync(ct));
    }
    public async Task<StudentAcademicSnapshot> SnapshotAsync(int student, CancellationToken ct)
    {
        var records = await MineAsync(student, ct);
        var summary = await db.AttendanceEntries.AsNoTracking()
            .Where(x => x.StudentId == student)
            .GroupBy(x => x.StudentId)
            .Select(g => new { Total = g.Count(), Present = g.Count(x => x.Present) })
            .SingleOrDefaultAsync(ct);
        return new(records.Attendance, records.Scores, summary?.Total ?? 0, summary?.Present ?? 0);
    }
    public async Task<bool> AttendanceBatchAsync(int actor, int scheduleId, DateOnly date, IReadOnlyCollection<AttendanceBatchEntryInput> entries, CancellationToken ct)
    {
        var slot = await Assigned(actor).SingleOrDefaultAsync(x => x.ScheduleId == scheduleId, ct);
        if (slot == null || date > Today || date < Today.AddDays(-180) ||
            !string.Equals(slot.DayOfWeek, date.DayOfWeek.ToString(), StringComparison.OrdinalIgnoreCase)) return false;

        var rosterIds = await Roster(slot).AsNoTracking().OrderBy(x => x.StudentId)
            .Select(x => x.StudentId).Take(201).ToListAsync(ct);
        if (rosterIds.Count == 0 || rosterIds.Count > 200 || entries == null || entries.Count != rosterIds.Count) return false;

        var statuses = new Dictionary<int, string>();
        foreach (var entry in entries)
        {
            var status = entry.Status?.Trim().ToLowerInvariant();
            if (entry.StudentId <= 0 || status is not ("unmarked" or "present" or "absent") ||
                !statuses.TryAdd(entry.StudentId, status)) return false;
        }
        if (rosterIds.Any(id => !statuses.ContainsKey(id)) || statuses.Keys.Any(id => !rosterIds.Contains(id))) return false;

        var existing = await db.AttendanceEntries
            .Where(x => x.ScheduleId == scheduleId && x.SessionDate == date && rosterIds.Contains(x.StudentId))
            .ToDictionaryAsync(x => x.StudentId, ct);
        var changed = false;
        foreach (var studentId in rosterIds)
        {
            var status = statuses[studentId];
            var hasRecord = existing.TryGetValue(studentId, out var row);
            if (status == "unmarked")
            {
                if (hasRecord) { db.AttendanceEntries.Remove(row!); changed = true; }
                continue;
            }

            var present = status == "present";
            if (!hasRecord)
            {
                db.AttendanceEntries.Add(new AttendanceEntry
                {
                    ScheduleId = scheduleId, StudentId = studentId, SessionDate = date,
                    Present = present, UpdatedAt = DateTime.UtcNow
                });
                changed = true;
            }
            else if (row!.Present != present)
            {
                row.Present = present;
                row.UpdatedAt = DateTime.UtcNow;
                changed = true;
            }
        }
        return !changed || await Save(ct);
    }

    public async Task<bool> AttendanceAsync(int actor,int scheduleId,int student,DateOnly date,bool present,CancellationToken ct)
    {
        var slot = await Assigned(actor).SingleOrDefaultAsync(x=>x.ScheduleId==scheduleId,ct);
        if (slot==null || date>Today || date<Today.AddDays(-180) || !string.Equals(slot.DayOfWeek,date.DayOfWeek.ToString(),StringComparison.OrdinalIgnoreCase) || !await Roster(slot).AnyAsync(x=>x.StudentId==student,ct)) return false;
        var row = await db.AttendanceEntries.SingleOrDefaultAsync(x=>x.ScheduleId==scheduleId && x.StudentId==student && x.SessionDate==date,ct);
        if(row==null){row=new AttendanceEntry{ScheduleId=scheduleId,StudentId=student,SessionDate=date};db.AttendanceEntries.Add(row);}
        row.Present=present;row.UpdatedAt=DateTime.UtcNow;
        return await Save(ct);
    }
    public async Task<bool> ScoresBatchAsync(int actor, int scheduleId, string? term, string? assessment, decimal maximum, IReadOnlyCollection<AssessmentBatchEntryInput>? entries, CancellationToken ct)
    {
        term = term?.Trim().ToUpperInvariant();
        assessment = assessment?.Trim().ToUpperInvariant();
        var slot = await Assigned(actor).SingleOrDefaultAsync(x => x.ScheduleId == scheduleId, ct);
        if (slot == null || string.IsNullOrWhiteSpace(term) || term.Length > 20 ||
            string.IsNullOrWhiteSpace(assessment) || assessment.Length > 30 ||
            maximum <= 0 || maximum > 1000 || decimal.Round(maximum, 2) != maximum ||
            entries == null) return false;

        var rosterIds = await Roster(slot).AsNoTracking().OrderBy(x => x.StudentId)
            .Select(x => x.StudentId).Take(201).ToListAsync(ct);
        if (rosterIds.Count == 0 || rosterIds.Count > 200 || entries.Count != rosterIds.Count) return false;

        var submitted = new Dictionary<int, decimal?>();
        foreach (var entry in entries)
        {
            if (entry.StudentId <= 0 ||
                (entry.Score.HasValue && (entry.Score.Value < 0 || entry.Score.Value > maximum ||
                    decimal.Round(entry.Score.Value, 2) != entry.Score.Value)) ||
                !submitted.TryAdd(entry.StudentId, entry.Score)) return false;
        }
        if (rosterIds.Any(id => !submitted.ContainsKey(id)) || submitted.Keys.Any(id => !rosterIds.Contains(id))) return false;

        var existing = await db.AssessmentScores
            .Where(x => x.FacultyId == actor && x.CourseCode == slot.CourseCode &&
                x.Term == term && x.Assessment == assessment && rosterIds.Contains(x.StudentId))
            .ToDictionaryAsync(x => x.StudentId, ct);

        var changed = false;
        foreach (var studentId in rosterIds)
        {
            var score = submitted[studentId];
            var hasRecord = existing.TryGetValue(studentId, out var row);
            if (!score.HasValue)
            {
                if (hasRecord) { db.AssessmentScores.Remove(row!); changed = true; }
                continue;
            }
            if (!hasRecord)
            {
                db.AssessmentScores.Add(new AssessmentScore
                {
                    FacultyId = actor, StudentId = studentId, CourseCode = slot.CourseCode,
                    Term = term, Assessment = assessment, Score = score.Value,
                    Maximum = maximum, UpdatedAt = DateTime.UtcNow
                });
                changed = true;
            }
            else if (row!.Score != score.Value || row.Maximum != maximum)
            {
                row.Score = score.Value;
                row.Maximum = maximum;
                row.UpdatedAt = DateTime.UtcNow;
                changed = true;
            }
        }
        return !changed || await Save(ct);
    }

    public async Task<bool> ScoreAsync(int actor,int scheduleId,int student,string? term,string? assessment,decimal score,decimal maximum,CancellationToken ct)
    {
        term=term?.Trim().ToUpperInvariant();assessment=assessment?.Trim().ToUpperInvariant();
        var slot=await Assigned(actor).SingleOrDefaultAsync(x=>x.ScheduleId==scheduleId,ct);
        if(slot==null||string.IsNullOrWhiteSpace(term)||term.Length>20||string.IsNullOrWhiteSpace(assessment)||assessment.Length>30||maximum<=0||maximum>1000||score<0||score>maximum||decimal.Round(score,2)!=score||decimal.Round(maximum,2)!=maximum||!await Roster(slot).AnyAsync(x=>x.StudentId==student,ct))return false;
        var row=await db.AssessmentScores.SingleOrDefaultAsync(x=>x.FacultyId==actor&&x.StudentId==student&&x.CourseCode==slot.CourseCode&&x.Term==term&&x.Assessment==assessment,ct);
        if(row==null){row=new AssessmentScore{FacultyId=actor,StudentId=student,CourseCode=slot.CourseCode,Term=term,Assessment=assessment};db.AssessmentScores.Add(row);}
        row.Score=score;row.Maximum=maximum;row.UpdatedAt=DateTime.UtcNow;
        return await Save(ct);
    }
    private async Task<bool> Save(CancellationToken ct)
    {
        try {await db.SaveChangesAsync(ct);return true;}
        catch(DbUpdateException){db.ChangeTracker.Clear();return false;}
    }
}
