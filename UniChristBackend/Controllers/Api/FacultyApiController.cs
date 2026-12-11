using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniChristBackend.Models;
using UniChristBackend.Services;

namespace UniChristBackend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacultyApiController : ControllerBase
    {
        private readonly IFacultyLocationService _facultyService;

        public FacultyApiController(IFacultyLocationService facultyService)
        {
            _facultyService = facultyService;
        }

        [HttpGet("live-status")]
        public async Task<ActionResult<IEnumerable<FacultyLiveLocationDto>>> GetLiveFacultyStatus(
            [FromQuery] string? day = null,
            [FromQuery] string? time = null,
            [FromQuery] string? search = null)
        {
            var results = await _facultyService.GetLiveFacultyLocationsAsync(day, time, search);
            return Ok(results);
        }

        [HttpGet("{facultyId}/timetable")]
        public async Task<IActionResult> GetTimetable(int facultyId)
        {
            var timetable = await _facultyService.GetFacultyTimetableAsync(facultyId);
            return Ok(timetable);
        }

        [Authorize(Roles = "FACULTY,HOD,ADMIN")]
        [HttpPost("simulate-override")]
        public async Task<IActionResult> SimulateStatusOverride([FromBody] SimulateOverrideDto request)
        {
            var entry = await _facultyService.AddOverrideAsync(request);
            return Ok(new
            {
                success = true,
                overrideId = entry.OverrideId,
                message = $"Status override ({entry.StatusType}) registered for faculty #{entry.FacultyId}."
            });
        }
    }
}
