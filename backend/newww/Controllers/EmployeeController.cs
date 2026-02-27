using Microsoft.AspNetCore.Mvc;
using newww.DTOs;
using newww.Services.Interfaces;

namespace newww.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController(IEmployeeService _service) : ControllerBase
    {
        [HttpGet("getAllEmployee")]
        public async Task<IActionResult> GetAllEmployee()
        {
            try
            {
                return Ok(await _service.GetAllEmployeesDetailAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpPost("createEmployee")]
        public async Task<IActionResult> Create(CreateEmployeeDto dto)
        {
            try
            {
                var result = await _service.CreateEmployeeAsync(dto);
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
