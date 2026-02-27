using Microsoft.AspNetCore.Mvc;
using newww.Services.Interfaces;

namespace newww.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController(IAttendanceService _service) : ControllerBase
    {
        [HttpGet("daily-attendance/{date}")]
        public async Task<IActionResult> GetReportByDateAsync(DateTime date)
        {
            try
            {
                return Ok(await _service.GetAttendanceReportByDateAsync(date));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
