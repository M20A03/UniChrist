using UniChristBackend.Data;
using UniChristBackend.Models;
namespace UniChristBackend.Services;

internal static class ClassNoticeScope
{
    // A changed timetable cannot silently transfer a notice to a new author or section.
    internal static IQueryable<ClassNotice> Current(UniChristDbContext db) =>
        db.ClassNotices.Where(n => n.Schedule!.FacultyId == n.AuthorId &&
            n.Schedule.Faculty!.User!.IsActive && n.Schedule.Faculty.User.Role!.RoleName == "FACULTY" &&
            n.Schedule.Faculty.DeptId == n.DeptId && n.Schedule.CourseCode == n.CourseCode &&
            n.Schedule.ClassSection == n.Section);

    private static IQueryable<ClassNotice> Enrolled(UniChristDbContext db, int student) =>
        Current(db).Where(n => !n.Withdrawn && db.Students.Any(s => s.StudentId == student &&
            s.User!.IsActive && s.User.Role!.RoleName == "STUDENT" &&
            s.DeptId == n.DeptId && s.ClassSection == n.Section));

    // An inbox receipt proves the student was also in the original audience.
    internal static IQueryable<ClassNotice> Delivered(UniChristDbContext db, int student) =>
        Enrolled(db, student).Where(n => db.ProjectNotifications.Any(m =>
            m.Kind == "CLASS" && m.UserId == student && m.DedupKey == n.NoticeKey));

    internal static IQueryable<ProjectNotification> Inbox(UniChristDbContext db, int actor)
    {
        var permitted = Enrolled(db, actor).Select(n => n.NoticeKey);
        return db.ProjectNotifications.Where(m => m.UserId == actor &&
            (m.Kind != "CLASS" || permitted.Contains(m.DedupKey!)));
    }
}
