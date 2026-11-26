using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet("helthCheck")]
        public IActionResult HelthCheck() 
        {
            return Ok(new {Status="Success", Message = "API is running..." });
        }
    }
}
