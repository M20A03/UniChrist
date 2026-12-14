using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UniChristBackend.Models;

[Table("phase3_notifications")]
public sealed class ProjectNotification
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    [MaxLength(32)] public string Kind { get; set; } = "";
    [MaxLength(160)] public string Message { get; set; } = "";
    [MaxLength(120)] public string Path { get; set; } = "";
    [MaxLength(120)] public string? DedupKey { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
public sealed record NotificationRow(long Id,string Kind,string Message,string Path,DateTime CreatedAt,DateTime? ReadAt);
public sealed record LiveMetric(string Label,int Count,string Path);
public sealed record LiveWorkspace(int Unread,IReadOnlyList<NotificationRow> Notifications,IReadOnlyList<LiveMetric> Metrics,DateTime UpdatedAt);
