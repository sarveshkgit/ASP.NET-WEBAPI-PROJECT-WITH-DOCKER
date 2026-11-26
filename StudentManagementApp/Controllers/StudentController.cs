using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementApp.Models;
using StudentManagementApp.Services;

namespace StudentManagementApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentInterface _studentInterface;
        public StudentController(IStudentInterface studentInterface)
        {
                _studentInterface = studentInterface;
        }

        [HttpGet("AllStudents")]
        public IActionResult GetAllStudents()
        {
            var resultData = _studentInterface.GetAll();
            if(resultData != null)
            {
                return Ok(new { Status = "Success", Message = "", data = resultData });
            }
            return Ok(new { Status = "failed", Message = "something is wrong" });
        }

        [HttpGet("StudentById")]
        public IActionResult GetStudentById(int id)
        {
            var resultData = _studentInterface.GetbyId(id);
            if (resultData != null)
            {
                return Ok(new { Status = "Success", Message = "", data = resultData });
            }
            return Ok(new { Status = "failed", Message = "something is wrong" });
        }

        [HttpPost("SaveStudentDetails")]
        public IActionResult SaveStudentDetails(StudentModelRequest model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var resultData = _studentInterface.Add(model);
            if (resultData != null)
            {
                return Ok(new { Status = "Success", Message = "", data = resultData });
            }
            return Ok(new { Status = "failed", Message = "something is wrong" });
        }
    }
}
