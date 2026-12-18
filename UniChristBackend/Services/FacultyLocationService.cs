using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
using UniChristBackend.Models;

namespace UniChristBackend.Services
{
    public interface IFacultyLocationService
    {
        Task<List<FacultyLiveLocationDto>> GetLiveFacultyLocationsAsync(string? day = null, string? time = null, string? search = null);
        Task<List<FacultyTimetable>> GetFacultyTimetableAsync(int facultyId);
        Task<FacultyStatusOverride> AddOverrideAsync(SimulateOverrideDto request);
    }

    public class FacultyLocationService : IFacultyLocationService
    {
        private readonly UniChristDbContext _context;

        public FacultyLocationService(UniChristDbContext context)
        {
            _context = context;
        }

        public async Task<List<FacultyLiveLocationDto>> GetLiveFacultyLocationsAsync(string? day = null, string? time = null, string? search = null)
        {
            var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromMinutes(330)).DateTime;
            var currentDay = string.IsNullOrWhiteSpace(day)
                ? now.DayOfWeek.ToString().ToUpperInvariant()
                : day.Trim().ToUpperInvariant();

            if (!TimeSpan.TryParse(time, out var currentTime))
            {
                currentTime = now.TimeOfDay;
            }

            var faculties = await _context.Faculties.AsNoTracking()
                .Where(f => f.User!.IsActive)
                .Include(f => f.User)
                .Include(f => f.Department)
                .Include(f => f.CabinRoom).ThenInclude(r => r!.Block)
                .Include(f => f.Timetables).ThenInclude(t => t.Room).ThenInclude(r => r!.Block)
                .ToListAsync();

            var today = now.Date;
            var previousDay = today.AddDays(-1);
            var previousTime = currentTime.Add(TimeSpan.FromDays(1));
            var overrides = currentDay == today.DayOfWeek.ToString().ToUpperInvariant()
                ? await _context.FacultyStatusOverrides.AsNoTracking()
                    .Include(o => o.AssignedRoom).ThenInclude(r => r!.Block)
                    .Where(o => (o.OverrideDate == today && o.StartTime <= currentTime && o.EndTime > currentTime)
                        || (o.OverrideDate == previousDay && o.EndTime > previousTime))
                    .OrderByDescending(o => o.OverrideDate).ThenByDescending(o => o.StartTime).ThenByDescending(o => o.OverrideId)
                    .ToListAsync()
                : new List<FacultyStatusOverride>();

            var results = new List<FacultyLiveLocationDto>();
            foreach (var faculty in faculties)
            {
                var facultyName = faculty.User?.FullName ?? "Unknown Faculty";
                var deptName = faculty.Department?.DeptName ?? "Department not assigned";
                if (!string.IsNullOrWhiteSpace(search) &&
                    !facultyName.Contains(search, StringComparison.OrdinalIgnoreCase) &&
                    !deptName.Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var cabinDesc = faculty.CabinRoom != null
                    ? $"{faculty.CabinRoom.RoomNumber} ({faculty.CabinRoom.Block?.BlockCode ?? "BLK-A"})"
                    : "Cabin not assigned";

                var activeOverride = overrides.FirstOrDefault(o => o.FacultyId == faculty.FacultyId);
                if (activeOverride != null)
                {
                    results.Add(new FacultyLiveLocationDto
                    {
                        FacultyId = faculty.FacultyId,
                        FacultyName = facultyName,
                        Designation = faculty.Designation,
                        DepartmentName = deptName,
                        StatusBadge = activeOverride.StatusType,
                        CurrentLocationDescription = activeOverride.AssignedRoom != null
                            ? $"{activeOverride.AssignedRoom.RoomNumber} ({activeOverride.AssignedRoom.Block?.BlockCode ?? "Campus"})"
                            : "Location not shared",
                        CabinRoomNumber = cabinDesc,
                        ConsultationHours = faculty.ConsultationHours,
                        LastUpdatedMessage = $"Faculty-reported availability until {activeOverride.OverrideDate.Add(activeOverride.EndTime):dd MMM HH:mm} IST"
                    });
                    continue;
                }

                var activeLecture = faculty.Timetables.FirstOrDefault(t =>
                    t.DayOfWeek.Equals(currentDay, StringComparison.OrdinalIgnoreCase) &&
                    t.StartTime <= currentTime &&
                    t.EndTime > currentTime);

                if (activeLecture != null)
                {
                    var roomDesc = activeLecture.Room != null
                        ? $"{activeLecture.Room.RoomNumber} ({activeLecture.Room.Block?.BlockCode ?? "BLK-A"})"
                        : "Assigned Lecture Room";

                    results.Add(new FacultyLiveLocationDto
                    {
                        FacultyId = faculty.FacultyId,
                        FacultyName = facultyName,
                        Designation = faculty.Designation,
                        DepartmentName = deptName,
                        StatusBadge = "IN_CLASS",
                        CurrentLocationDescription = roomDesc,
                        ActiveCourse = $"{activeLecture.CourseCode} - {activeLecture.CourseName}",
                        ActiveClassSection = activeLecture.ClassSection,
                        CabinRoomNumber = cabinDesc,
                        ConsultationHours = faculty.ConsultationHours,
                        LastUpdatedMessage = $"In Class ({activeLecture.ClassSection}) until {activeLecture.EndTime:hh\\:mm}"
                    });
                }
                else
                {
                    results.Add(new FacultyLiveLocationDto
                    {
                        FacultyId = faculty.FacultyId,
                        FacultyName = facultyName,
                        Designation = faculty.Designation,
                        DepartmentName = deptName,
                        StatusBadge = "AVAILABLE",
                        CurrentLocationDescription = cabinDesc,
                        CabinRoomNumber = cabinDesc,
                        ConsultationHours = faculty.ConsultationHours,
                        LastUpdatedMessage = "No class scheduled; physical presence is not verified"
                    });
                }
            }

            return results;
        }

        public async Task<List<FacultyTimetable>> GetFacultyTimetableAsync(int facultyId)
        {
            return await _context.FacultyTimetables.AsNoTracking()
                .Include(t => t.Room).ThenInclude(r => r!.Block)
                .Where(t => t.FacultyId == facultyId)
                .OrderBy(t => t.DayOfWeek)
                .ThenBy(t => t.PeriodNumber)
                .ToListAsync();
        }

        public async Task<FacultyStatusOverride> AddOverrideAsync(SimulateOverrideDto request)
        {
            var status = request.StatusType?.Trim().ToUpperInvariant();
            if (status is not ("IN_MEETING" or "ON_LEAVE" or "EXAM_DUTY" or "SPECIAL_DUTY" or "AVAILABLE")
                || request.DurationMinutes < 15 || request.DurationMinutes > 480 || request.Notes?.Length > 255)
                throw new ArgumentException("Choose a valid status, duration (15–480 minutes), and note of at most 255 characters.");
            if (!await _context.Faculties.AnyAsync(f => f.FacultyId == request.FacultyId && f.User!.IsActive))
                throw new ArgumentException("Active faculty profile required.");
            if (request.AssignedRoomId.HasValue && !await _context.CampusRooms.AnyAsync(r => r.RoomId == request.AssignedRoomId.Value))
                throw new ArgumentException("Selected room does not exist.");
            var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromMinutes(330)).DateTime;
            var startTime = now.TimeOfDay;
            var endTime = startTime.Add(TimeSpan.FromMinutes(request.DurationMinutes));

            var entry = new FacultyStatusOverride
            {
                FacultyId = request.FacultyId,
                OverrideDate = now.Date,
                StartTime = startTime,
                EndTime = endTime,
                StatusType = status,
                AssignedRoomId = request.AssignedRoomId,
                Notes = request.Notes ?? "Faculty availability override"
            };

            _context.FacultyStatusOverrides.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }
    }
}
