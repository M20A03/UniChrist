using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace UniChristBackend.Models;

[Table("phase3_class_notices"), Index(nameof(NoticeKey), IsUnique = true), Index(nameof(RequestKey), IsUnique = true)]
public sealed class ClassNotice
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public FacultyTimetable? Schedule { get; set; }
    public int AuthorId { get; set; }
    public int DeptId { get; set; }
    [MaxLength(20)] public string Section { get; set; } = "";
    [MaxLength(30)] public string CourseCode { get; set; } = "";
    [MaxLength(64)] public string NoticeKey { get; set; } = "";
    [MaxLength(64)] public string RequestKey { get; set; } = "";
    [MaxLength(120)] public string Title { get; set; } = "";
    [MaxLength(1500)] public string Body { get; set; } = "";
    [ConcurrencyCheck] public int Version { get; set; } = 1;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool Withdrawn { get; set; }
}
public sealed record ClassBoard(List<FacultyTimetable> Slots, List<ClassNotice> Notices);
