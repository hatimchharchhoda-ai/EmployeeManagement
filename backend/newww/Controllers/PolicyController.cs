using Microsoft.AspNetCore.Mvc;
using newww.Services.Interfaces;

namespace newww.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PolicyController(IPolicyService _service) : ControllerBase
    {
        [HttpGet("getPolicy")]
        public async Task<IActionResult> GetPolicies()
        {
            try
            {
                return Ok(await _service.GetAllPolicyAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("getOne/{id}")]
        public async Task<IActionResult> GetOneAsync(int id)
        {
            try
            {
                return Ok(await _service.GetPolicyByIdAsync(id));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
