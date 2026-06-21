using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
    //https://localhost:portnumber/api/student
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        //GET
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            string[] studentNames = new string[] { "raj","radha", "prem", "akash", "vishal" };
            return Ok(studentNames);
        }
    }
}
