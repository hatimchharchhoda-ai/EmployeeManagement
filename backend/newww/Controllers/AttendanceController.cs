using Microsoft.AspNetCore.Mvc;
using newww.DTOs;
using newww.Services.Interfaces;

namespace newww.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController(IAttendanceService _service) : ControllerBase
    {
        [HttpPost("createAttendance")]
        public async Task<IActionResult> Create(CreateAttendanceDto dto)
        {
            try
            {
                var result = await _service.CreateAttendanceAsync(dto);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
