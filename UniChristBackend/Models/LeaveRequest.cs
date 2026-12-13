using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniChristBackend.Models;

[Table("leave_requests")]
public sealed class LeaveRequest
{
    [Key, Column("request_id")] public int RequestId { get; set; }
    [Column("student_id")] public int StudentId { get; set; }
    [Column("form_type"), Required, MaxLength(10)] public string FormType { get; set; } = "";
    [Column("absence_date", TypeName = "date")] public DateOnly AbsenceDate { get; set; }
    [Column("reason"), Required, MaxLength(500)] public string Reason { get; set; } = "";
    [Column("status"), Required, MaxLength(20), ConcurrencyCheck] public string Status { get; set; } = "PENDING";
    [Column("created_at")] public DateTime CreatedAt { get; set; }
    [Column("reviewed_by_user_id")] public int? ReviewedByUserId { get; set; }
    [Column("reviewed_at")] public DateTime? ReviewedAt { get; set; }
    [Column("review_note"), MaxLength(500)] public string? ReviewNote { get; set; }
    public Student? Student { get; set; }
    public User? Reviewer { get; set; }
}

public sealed record LeaveRequestRow(int RequestId, string StudentName, string RegisterNumber, string FormType, DateOnly AbsenceDate, string Reason, string Status, DateTime CreatedAt, DateTime? ReviewedAt, string? ReviewNote);
