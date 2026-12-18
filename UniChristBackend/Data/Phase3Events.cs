using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UniChristBackend.Models;
namespace UniChristBackend.Data;

// Records user-facing events in the SAME SaveChanges transaction as the source mutation.
// Never copy free-text notes, health details, marks, names, credentials or uploaded documents.
internal static class Phase3Events
{
    internal static List<ProjectNotification> Capture(UniChristDbContext db)
    {
        var result = new List<ProjectNotification>();
        foreach(var entry in db.ChangeTracker.Entries().Where(e=>e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToList())
        {
            bool Added()=>entry.State==EntityState.Added;
            bool Changed(string field)=>Added()||(entry.State==EntityState.Modified&&entry.Property(field).IsModified);
            void Add(int user,string kind,string message,string path)
            {
                if(user>0)result.Add(new ProjectNotification{UserId=user,Kind=kind,Message=message,Path=path});
            }
            switch(entry.Entity)
            {
                case ParkingReservation x when Changed(nameof(ParkingReservation.Active)):
                    Add(x.StudentId,"PARKING",x.Active==null?"Project parking reservation cancelled.":"Project parking reservation confirmed.","/student/parking/reservations");break;
                case LeaveRequest x when Changed(nameof(LeaveRequest.Status)):
                    Add(x.StudentId,"LEAVE","Leave request: "+x.Status,"/student/forms");break;
                case CafeteriaOrder x when Changed(nameof(CafeteriaOrder.OrderStatus)):
                    Add(x.UserId,"DINING","Cafeteria order: "+x.OrderStatus,"/student/cafeteria");break;
                case Grievance x when Changed(nameof(Grievance.Status))||Changed(nameof(Grievance.Priority)):
                    Add(x.StudentId,"GRIEVANCE","Grievance updated: "+x.Status+" · "+x.Priority,"/student/grievance");break;
                case CampusReservation x when Changed(nameof(CampusReservation.Status)):
                    Add(x.StudentId,"RESERVATION","Campus reservation: "+x.Status,"/notifications");break;
                case MedicalRequest x when Changed(nameof(MedicalRequest.Status)):
                    Add(x.StudentId,"APPOINTMENT","A private appointment request was updated.","/student/medical");break;
                case LostFoundReport x when Changed(nameof(LostFoundReport.Status)):
                    Add(x.StudentId,"LOST_FOUND","Item report: "+x.Status,"/student/lostfound");break;
                case LostFoundClaim x when Changed(nameof(LostFoundClaim.Status)):
                    Add(x.StudentId,"LOST_FOUND","Ownership claim: "+x.Status,"/student/lostfound");break;
                case LibraryRequest x when Changed(nameof(LibraryRequest.Status)):
                    Add(x.StudentId,"LIBRARY","Library request: "+x.Status,"/student/library");break;
                case PrintJob x when Changed(nameof(PrintJob.Status)):
                    Add(x.StudentId,"PRINTING","Print request: "+x.Status,"/student/printing");break;
                case AttendanceEntry x when Changed(nameof(AttendanceEntry.Present)) || entry.State == EntityState.Deleted:
                    Add(x.StudentId,"ACADEMIC",entry.State == EntityState.Deleted ? "An attendance record was cleared." : "An attendance record was saved.","/student/attendance");break;
                case AssessmentScore x when Changed(nameof(AssessmentScore.Score)) || Changed(nameof(AssessmentScore.Maximum)) || entry.State == EntityState.Deleted:
                    Add(x.StudentId, "ACADEMIC", entry.State == EntityState.Deleted ? "An assessment score was cleared." : "An assessment record was saved.", "/student/marks"); break;
            }
        }
        return result;
    }
}
