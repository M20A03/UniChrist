using System.Data;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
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
            var now = DateTime.Now;
            var currentDay = string.IsNullOrWhiteSpace(day)
                ? now.DayOfWeek.ToString().ToUpperInvariant()
                : day.Trim().ToUpperInvariant();

            if (!TimeSpan.TryParse(time, out var currentTime))
            {
                currentTime = now.TimeOfDay;
            }

            // Try calling MySQL Stored Procedure sp_GetFacultyCurrentLocation via ADO.NET first
            try
            {
                var conn = _context.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_GetFacultyCurrentLocation";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new MySqlParameter("p_faculty_id", 0));
                cmd.Parameters.Add(new MySqlParameter("p_day", currentDay));
                cmd.Parameters.Add(new MySqlParameter("p_time", currentTime));

                var spResults = new List<FacultyLiveLocationDto>();
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    spResults.Add(new FacultyLiveLocationDto
                    {
                        FacultyId = reader.GetInt32("faculty_id"),
                        FacultyName = reader.GetString("faculty_name"),
                        Designation = reader.GetString("designation"),
                        DepartmentName = reader.GetString("department_name"),
                        StatusBadge = reader.GetString("status_badge"),
                        CurrentLocationDescription = reader.GetString("current_location"),
                        ActiveCourse = reader.IsDBNull("course_code") ? null : $"{reader.GetString("course_code")} - {reader.GetString("course_name")}",
                        ActiveClassSection = reader.IsDBNull("class_section") ? null : reader.GetString("class_section"),
                        ConsultationHours = reader.IsDBNull("consultation_hours") ? null : reader.GetString("consultation_hours"),
                        LastUpdatedMessage = $"Live via sp_GetFacultyCurrentLocation ({currentDay} {currentTime:hh\\:mm})"
                    });
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    spResults = spResults
                        .Where(f => f.FacultyName.Contains(search, StringComparison.OrdinalIgnoreCase)
                                 || f.DepartmentName.Contains(search, StringComparison.OrdinalIgnoreCase)
                                 || f.CurrentLocationDescription.Contains(search, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                return spResults;
            }
            catch
            {
                // Fallback to EF Core LINQ query if stored procedure has not yet been loaded into MySQL
            }

            var faculties = await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Department)
                .Include(f => f.CabinRoom).ThenInclude(r => r!.Block)
                .Include(f => f.Timetables).ThenInclude(t => t.Room).ThenInclude(r => r!.Block)
                .ToListAsync();

            var overrides = await _context.FacultyStatusOverrides
                .Include(o => o.AssignedRoom).ThenInclude(r => r!.Block)
                .Where(o => o.OverrideDate == DateTime.Today && o.StartTime <= currentTime && o.EndTime >= currentTime)
                .ToListAsync();

            var results = new List<FacultyLiveLocationDto>();
            foreach (var faculty in faculties)
            {
                var facultyName = faculty.User?.FullName ?? "Unknown Faculty";
                var deptName = faculty.Department?.DeptName ?? "Department of Computer Science";
                if (!string.IsNullOrWhiteSpace(search) &&
                    !facultyName.Contains(search, StringComparison.OrdinalIgnoreCase) &&
                    !deptName.Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var cabinDesc = faculty.CabinRoom != null
                    ? $"{faculty.CabinRoom.RoomNumber} ({faculty.CabinRoom.Block?.BlockCode ?? "BLK-A"})"
                    : "Staff Room 304 (BLK-A)";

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
                            : activeOverride.Notes ?? "Active Duty / Meeting",
                        CabinRoomNumber = cabinDesc,
                        ConsultationHours = faculty.ConsultationHours,
                        LastUpdatedMessage = $"Override: {activeOverride.Notes ?? activeOverride.StatusType}"
                    });
                    continue;
                }

                var activeLecture = faculty.Timetables.FirstOrDefault(t =>
                    t.DayOfWeek.Equals(currentDay, StringComparison.OrdinalIgnoreCase) &&
                    t.StartTime <= currentTime &&
                    t.EndTime >= currentTime);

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
                        LastUpdatedMessage = "Available in Cabin"
                    });
                }
            }

            return results;
        }

        public async Task<List<FacultyTimetable>> GetFacultyTimetableAsync(int facultyId)
        {
            return await _context.FacultyTimetables
                .Include(t => t.Room).ThenInclude(r => r!.Block)
                .Where(t => t.FacultyId == facultyId)
                .OrderBy(t => t.DayOfWeek)
                .ThenBy(t => t.PeriodNumber)
                .ToListAsync();
        }

        public async Task<FacultyStatusOverride> AddOverrideAsync(SimulateOverrideDto request)
        {
            var startTime = DateTime.Now.TimeOfDay;
            var endTime = startTime.Add(TimeSpan.FromMinutes(Math.Max(15, request.DurationMinutes)));

            var entry = new FacultyStatusOverride
            {
                FacultyId = request.FacultyId,
                OverrideDate = DateTime.Today,
                StartTime = startTime,
                EndTime = endTime,
                StatusType = request.StatusType,
                AssignedRoomId = request.AssignedRoomId,
                Notes = request.Notes ?? "Faculty availability override"
            };

            _context.FacultyStatusOverrides.Add(entry);
            await _context.SaveChangesAsync();
            return entry;
        }
    }
}
