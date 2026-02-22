using studentApi.DTO;
using studentApi.Managers;
using studentApi.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace studentApi.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private StudentManager studentManager;

        public StudentController(StudentManager studentManager) { 
            this.studentManager = studentManager;
        }

        [HttpGet]
        [Route("GetStudents")]
        [Authorize(Roles = "teacher")]
        public List<Student> GetStudents()
        {
            return studentManager.GetStudents();
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            if (id < 1) return BadRequest();

            var st = studentManager.GetStudentById(id);
            if (st is not null)
            {
                var stu= new studentDTO() { Age = st.Age , Name = st.Name , DepartmentID=st.DepartmentID , DeptName=st.Department.Name };
                return Ok(stu);
            }
            return NotFound();
        }

        [HttpGet("GetStudentByName")]
        public IActionResult GetStudentByName([FromQuery]string name)
        {
            return Ok(studentManager.GetStudentByName(name));
        }

        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromBody]Student student)
        {
            studentManager.AddStudent(student);
            return Created();
        }
    }
}
