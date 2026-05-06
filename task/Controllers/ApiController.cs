using Microsoft.AspNetCore.Mvc;

namespace task.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        
        [HttpGet("ping")]
        public async Task<IActionResult> Test()
        {
            return Ok("pong");
        }
    }
}
