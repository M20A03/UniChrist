using Microsoft.EntityFrameworkCore;
using UniChristBackend.Models;

namespace UniChristBackend.Data
{
    public class UniChristDbContext : DbContext
    {
        public UniChristDbContext(DbContextOptions<UniChristDbContext> options) : base(options)
        {
        }

        public DbSet<ClassNotice> ClassNotices => Set<ClassNotice>();
        public DbSet<ProjectNotification> ProjectNotifications => Set<ProjectNotification>();
        // Capture notifications for all application write paths, including synchronous development fixtures.
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            var events=Phase3Events.Capture(this);
            ProjectNotifications.AddRange(events);
            try{return base.SaveChanges(acceptAllChangesOnSuccess);}
            catch{foreach(var row in events)Entry(row).State=EntityState.Detached;throw;}
        }
        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,CancellationToken cancellationToken=default)
        {
            var events=Phase3Events.Capture(this);
            ProjectNotifications.AddRange(events);
            try{return await base.SaveChangesAsync(acceptAllChangesOnSuccess,cancellationToken);}
            catch{foreach(var row in events)Entry(row).State=EntityState.Detached;throw;}
        }
        public DbSet<VendorAssignment> VendorAssignments => Set<VendorAssignment>();
        public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
        public DbSet<PrintDocument> PrintDocuments => Set<PrintDocument>();
        public DbSet<AcademicResourceLink> AcademicResources => Set<AcademicResourceLink>();
        public DbSet<CampusOffering> CampusOfferings => Set<CampusOffering>();
        public DbSet<CampusReservation> CampusReservations => Set<CampusReservation>();
        public DbSet<MedicalRequest> MedicalRequests => Set<MedicalRequest>();
        public DbSet<LostFoundReport> LostFoundReports => Set<LostFoundReport>();
        public DbSet<LostFoundClaim> LostFoundClaims => Set<LostFoundClaim>();
        public DbSet<LibraryRequest> LibraryRequests => Set<LibraryRequest>();
        public DbSet<AttendanceEntry> AttendanceEntries => Set<AttendanceEntry>();
        public DbSet<AssessmentScore> AssessmentScores => Set<AssessmentScore>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<School> Schools => Set<School>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<CampusBlock> CampusBlocks => Set<CampusBlock>();
        public DbSet<CampusRoom> CampusRooms => Set<CampusRoom>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Faculty> Faculties => Set<Faculty>();
        public DbSet<FacultyTimetable> FacultyTimetables => Set<FacultyTimetable>();
        public DbSet<FacultyStatusOverride> FacultyStatusOverrides => Set<FacultyStatusOverride>();
        public DbSet<CafeteriaVendor> CafeteriaVendors => Set<CafeteriaVendor>();
        public DbSet<CafeteriaItem> CafeteriaItems => Set<CafeteriaItem>();
        public DbSet<CafeteriaPhoto> CafeteriaPhotos => Set<CafeteriaPhoto>();
        public DbSet<CafeteriaCheckout> CafeteriaCheckouts => Set<CafeteriaCheckout>();
        public DbSet<CafeteriaOrder> CafeteriaOrders => Set<CafeteriaOrder>();
        public DbSet<CafeteriaOrderItem> CafeteriaOrderItems => Set<CafeteriaOrderItem>();
        public DbSet<ParkingReservation> ParkingReservations => Set<ParkingReservation>();
        public DbSet<ParkingSlot> ParkingSlots => Set<ParkingSlot>();
        public DbSet<ParkingLog> ParkingLogs => Set<ParkingLog>();
        public DbSet<Grievance> Grievances => Set<Grievance>();
        public DbSet<GrievanceAuditLog> GrievanceAuditLogs => Set<GrievanceAuditLog>();
        public DbSet<BookCategory> BookCategories => Set<BookCategory>();
        public DbSet<LibraryBook> LibraryBooks => Set<LibraryBook>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ProjectNotification>(e=>{
                e.HasOne(x=>x.User).WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x=>new{x.UserId,x.ReadAt,x.Id});
                e.HasIndex(x=>new{x.UserId,x.Id});
                e.HasIndex(x=>new{x.UserId,x.DedupKey}).IsUnique();
            });

            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(x => x.Reviewer).WithMany().HasForeignKey(x => x.ReviewedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(x => new { x.StudentId, x.CreatedAt });
                entity.HasIndex(x => new { x.Status, x.CreatedAt });
            });

            modelBuilder.Entity<CampusReservation>().HasIndex(x => new { x.OfferingId, x.StudentId }).IsUnique();
            modelBuilder.Entity<MedicalRequest>().HasIndex(x => new { x.StudentId, x.PreferredDate, x.Slot }).IsUnique();
            modelBuilder.Entity<LostFoundClaim>().HasIndex(x => new { x.ReportId, x.StudentId }).IsUnique();
            modelBuilder.Entity<LibraryRequest>().HasIndex(x => new { x.StudentId, x.BookId });
            modelBuilder.Entity<AttendanceEntry>().HasIndex(x => new { x.ScheduleId, x.StudentId, x.SessionDate }).IsUnique();
            modelBuilder.Entity<AssessmentScore>().HasIndex(x => new { x.FacultyId, x.StudentId, x.CourseCode, x.Term, x.Assessment }).IsUnique();
            modelBuilder.Entity<PrintDocument>().HasOne(x=>x.Job).WithOne().HasForeignKey<PrintDocument>(x=>x.JobId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PrintJob>().HasIndex(x=>new{x.StudentId,x.CreatedAt});
            modelBuilder.Entity<AcademicResourceLink>().HasIndex(x=>new{x.ScheduleId,x.IsPublished});
            modelBuilder.Entity<VendorAssignment>().HasOne(x=>x.User).WithOne().HasForeignKey<VendorAssignment>(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<VendorAssignment>().HasOne(x=>x.Vendor).WithMany().HasForeignKey(x=>x.VendorId).OnDelete(DeleteBehavior.Restrict);
            // Retain academic and transactional history when users or catalogue entries are removed.
            foreach (var type in new[] { typeof(CampusReservation), typeof(MedicalRequest), typeof(LostFoundReport), typeof(LostFoundClaim), typeof(LibraryRequest), typeof(AttendanceEntry), typeof(AssessmentScore), typeof(PrintJob), typeof(AcademicResourceLink) })
                foreach (var fk in modelBuilder.Entity(type).Metadata.GetForeignKeys())
                    fk.DeleteBehavior = DeleteBehavior.Restrict;

            // Users & Roles
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasIndex(e => e.RoleName).IsUnique();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.RegisterNumber).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Student 1-to-1 User
            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<Student>(s => s.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Faculty 1-to-1 User
            modelBuilder.Entity<Faculty>()
                .HasOne(f => f.User)
                .WithOne(u => u.FacultyProfile)
                .HasForeignKey<Faculty>(f => f.FacultyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Room Unique constraint block + room_number
            modelBuilder.Entity<CampusRoom>()
                .HasIndex(r => new { r.BlockId, r.RoomNumber })
                .IsUnique();

            modelBuilder.Entity<CafeteriaPhoto>().HasOne(x=>x.Item).WithOne().HasForeignKey<CafeteriaPhoto>(x=>x.ItemId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CafeteriaCheckout>(e=>{
                e.HasIndex(x=>new{x.UserId,x.RequestKey}).IsUnique();
                e.HasOne(x=>x.User).WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x=>x.Order).WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<ParkingReservation>(e=>{
                e.HasOne(x=>x.Student).WithMany().HasForeignKey(x=>x.StudentId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x=>x.Slot).WithMany().HasForeignKey(x=>x.SlotId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x=>new{x.SlotId,x.StartUtc,x.Active}).IsUnique();
                e.HasIndex(x=>new{x.StudentId,x.StartUtc,x.Active}).IsUnique();
                e.HasIndex(x=>new{x.VehicleRegistration,x.StartUtc,x.Active}).IsUnique();
            });
            // ParkingSlot slot_code unique
            modelBuilder.Entity<ParkingSlot>()
                .HasIndex(p => p.SlotCode)
                .IsUnique();
        }
    }
}

