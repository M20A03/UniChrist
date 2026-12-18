using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UniChristBackend.Models;

// Project-configured catalogue only; no implied official university inventory or event openings.
[Table("phase2_offerings")]
public sealed class CampusOffering
{
    public int Id { get; set; }
    [MaxLength(12)] public string Kind { get; set; } = "";
    [MaxLength(160)] public string Title { get; set; } = "";
    [MaxLength(300)] public string Description { get; set; } = "";
    [Column(TypeName="decimal(9,2)")] public decimal UnitPrice { get; set; }
    [ConcurrencyCheck] public int Remaining { get; set; }
    [ConcurrencyCheck] public bool IsOpen { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
[Table("phase2_reservations")]
public sealed class CampusReservation
{
    public int Id { get; set; }
    public int OfferingId { get; set; }
    public CampusOffering? Offering { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [Column(TypeName="decimal(9,2)")] public decimal Amount { get; set; }
    [ConcurrencyCheck, MaxLength(16)] public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
[Table("phase2_medical_requests")]
public sealed class MedicalRequest
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public DateOnly PreferredDate { get; set; }
    [MaxLength(12)] public string Slot { get; set; } = "";
    [ConcurrencyCheck, MaxLength(16)] public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
[Table("phase2_lost_found")]
public sealed class LostFoundReport
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [MaxLength(8)] public string Kind { get; set; } = "";
    [MaxLength(120)] public string Title { get; set; } = "";
    [MaxLength(100)] public string Location { get; set; } = "";
    [ConcurrencyCheck, MaxLength(16)] public string Status { get; set; } = "PENDING";
    [ConcurrencyCheck] public int Revision { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
[Table("phase2_lost_claims")]
public sealed class LostFoundClaim
{
    public int Id { get; set; }
    public int ReportId { get; set; }
    public LostFoundReport? Report { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [MaxLength(300)] public string Evidence { get; set; } = "";
    [ConcurrencyCheck, MaxLength(16)] public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
}
[Table("phase2_library_requests")]
public sealed class LibraryRequest
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public LibraryBook? Book { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [ConcurrencyCheck, MaxLength(16)] public string Status { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateOnly? DueDate { get; set; }
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
}
[Table("phase2_attendance")]
public sealed class AttendanceEntry
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public FacultyTimetable? Schedule { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public DateOnly SessionDate { get; set; }
    [ConcurrencyCheck] public bool Present { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
[Table("phase2_scores")]
public sealed class AssessmentScore
{
    public int Id { get; set; }
    public int FacultyId { get; set; }
    public Faculty? Faculty { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [MaxLength(30)] public string CourseCode { get; set; } = "";
    [MaxLength(20)] public string Term { get; set; } = "";
    [MaxLength(30)] public string Assessment { get; set; } = "";
    [ConcurrencyCheck, Column(TypeName="decimal(6,2)")] public decimal Score { get; set; }
    [ConcurrencyCheck, Column(TypeName="decimal(6,2)")] public decimal Maximum { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
public sealed class AttendanceBatchEntryInput
{
    public int StudentId { get; set; }
    [MaxLength(12)] public string Status { get; set; } = "unmarked";
}
public sealed record AcademicStudent(int Id, string Name, string RegisterNumber);
public sealed record AcademicWorkspace(IReadOnlyList<FacultyTimetable> Schedules, IReadOnlyList<AcademicStudent> Students, IReadOnlyList<AttendanceEntry> Attendance, IReadOnlyList<AssessmentScore> Scores, int? SelectedSchedule);
public sealed record StudentAcademicRecords(IReadOnlyList<AttendanceEntry> Attendance, IReadOnlyList<AssessmentScore> Scores);
public sealed record StudentAcademicSnapshot(IReadOnlyList<AttendanceEntry> Attendance, IReadOnlyList<AssessmentScore> Scores, int AttendanceTotal, int AttendancePresent);
public sealed record CampusReservationPage(string Kind, IReadOnlyList<CampusOffering> Offerings, IReadOnlyList<CampusReservation> Reservations);
public sealed record LostFoundPage(IReadOnlyList<LostFoundReport> Reports, IReadOnlyList<LostFoundClaim> Claims);
public sealed record CampusAdminPage(IReadOnlyList<CampusOffering> Offerings, IReadOnlyList<CampusReservation> Reservations, IReadOnlyList<LostFoundReport> Reports, IReadOnlyList<LostFoundClaim> Claims, IReadOnlyList<LibraryRequest> Loans);

[Table("phase2_vendor_assignments")]
public sealed class VendorAssignment
{
    [Key] public int UserId {get;set;}
    public User? User {get;set;}
    public int VendorId {get;set;}
    public CafeteriaVendor? Vendor {get;set;}
}
public sealed record ProjectSetupPage(IReadOnlyList<Department> Departments,IReadOnlyList<CampusBlock> Blocks,IReadOnlyList<CampusRoom> Rooms,IReadOnlyList<Faculty> Faculty,IReadOnlyList<CafeteriaVendor> Vendors,IReadOnlyList<User> VendorUsers,IReadOnlyList<VendorAssignment> Assignments);

public sealed class AssessmentBatchEntryInput
{
    public int StudentId { get; set; }
    public decimal? Score { get; set; }
}
