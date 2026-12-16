using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{

    // https://localhost:promptnumber/api/students
    [Route("api/[controller]")]
    [ApiController]  // Controller Method
    public class StudentsController : ControllerBase
    {
        // GET: https://localhost:promptnumber/api/students
        [HttpGet] // Aktion Method
            public IActionResult GetAllStudents()
        {
            
            string[] studentNames = new string[] { "John", "Jane", "Mark", "Emily", "David" };

            return Ok(studentNames);
        }

    }

}