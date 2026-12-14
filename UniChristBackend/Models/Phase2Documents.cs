using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace UniChristBackend.Models;
[Table("phase2_print_jobs")]
public sealed class PrintJob
{
    public int Id {get;set;}
    public int StudentId {get;set;}
    public Student? Student {get;set;}
    public int RequestedPages {get;set;}
    public int Copies {get;set;}
    [MaxLength(20)] public string Mode {get;set;}="";
    [MaxLength(12)] public string Binding {get;set;}="";
    [ConcurrencyCheck,MaxLength(16)] public string Status {get;set;}="PENDING";
    public int? VerifiedPages {get;set;}
    [Column(TypeName="decimal(9,2)")] public decimal? Quote {get;set;}
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
    public int? ReviewedById {get;set;}
    public User? ReviewedBy {get;set;}
}
[Table("phase2_print_documents")]
public sealed class PrintDocument
{
    [Key] public int JobId {get;set;}
    public PrintJob? Job {get;set;}
    public int ByteCount {get;set;}
    [Column(TypeName="mediumblob")] public byte[] Content {get;set;}=[];
}
[Table("phase2_resources")]
public sealed class AcademicResourceLink
{
    public int Id {get;set;}
    public int ScheduleId {get;set;}
    public FacultyTimetable? Schedule {get;set;}
    [MaxLength(160)] public string Title {get;set;}="";
    [MaxLength(20)] public string Kind {get;set;}="";
    [MaxLength(500)] public string Url {get;set;}="";
    public bool IsPublished {get;set;}=true;
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
}
public sealed record ResourceWorkspace(IReadOnlyList<FacultyTimetable> Schedules,IReadOnlyList<AcademicResourceLink> Resources);
