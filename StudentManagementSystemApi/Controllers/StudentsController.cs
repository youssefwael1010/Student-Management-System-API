using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystemApi.Data;
using StudentManagementSystemApi.Dtos;
using StudentManagementSystemApi.Entities;
using StudentManagementSystemApi.Services;

namespace StudentManagementSystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _studentService;
        public StudentsController(StudentService studentService) 
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<ActionResult> GetStudents()
        {
            var students = await _studentService.GetAll();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentByID(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult> CreateStudent(StudentRequest request)
        {

            var IsEmailExist = await _studentService.EmailExists(request.Email);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (IsEmailExist)
            {
                return Conflict("Email already exists.");
            }

            var student = new Student
            {
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth,
                EnrollmentDate = request.EnrollmentDate
            };

            await _studentService.AddStudent(student);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.StudentId }, student);
        }

        [HttpGet("search")]
        public async Task<ActionResult> GetStudentByname([FromQuery] string name)
        {
            var student = await _studentService.GetStudentByName(name);
            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateStudent(int id, Student updatedStudent)
        {

            if (!ModelState.IsValid)
                return BadRequest();
                
            var student = await _studentService.FindStudent(id);
            if (student == null)
            {
                return NotFound();
            }

            var IsEmailExist = await _studentService.EmailExists(updatedStudent.Email,id);
            if (IsEmailExist) {
                return Conflict("Email already exists.");
            }

            await _studentService.UpdateStudent(updatedStudent,student);

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            var isDeleted = await _studentService.DeleteStudent(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }


        [HttpGet("{id}/courses")]
        public async Task<ActionResult> GetStudentCourses(int id)
        {
            var student = await _studentService.GetStudentByID(id);
            if (student == null)
                return NotFound();
            var students = await _studentService.GetStudentCourse(id);
            return Ok(student);
        }
    }
}
