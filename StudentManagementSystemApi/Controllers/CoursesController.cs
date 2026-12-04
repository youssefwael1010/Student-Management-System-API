using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystemApi.Dtos;
using StudentManagementSystemApi.Entities;
using StudentManagementSystemApi.Services;
using StudentManagementSystemApiApi.Services;

namespace StudentManagementSystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly CourseService _coursesService;
        public CoursesController(CourseService coursesService)
        {
            _coursesService = coursesService;
        }

       
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCourseById(int id)
        {
            var course = await _coursesService.GetCourseByID(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult> CreateCourse(CreateCourseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var course = new Course
            {
                Title = request.Name,
                Description = request.Description,
                Credits = request.Credits
            };

            await _coursesService.AddCourse(course);
            return CreatedAtAction(nameof(GetCourseById), new { id = course.CourseId }, course);
        }

       

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCourse(int id)
        {
            var course = await _coursesService.FindCourse(id);
            if (course.Enrollments.Count != 0)
            {
                return Conflict("");
            }

            var isDeleted= await _coursesService.DeleteCourse(course.CourseId);
            if (!isDeleted)
                    return NotFound();
            
            return NoContent();
        }


        [HttpGet("{id}/students")]
        public async Task<ActionResult> GetCourseStudents(int id)
        {
            var course = await _coursesService.GetCourseByID(id);
            if (course == null)
                return NotFound();
            var students = await _coursesService.GetCourseStudents(id);
            return Ok(students);
        }

        [HttpGet("{id}/average-grade")]
        public async Task<ActionResult> GetCoursAvgGrades(int id)
        {
            var course = await _coursesService.GetCourseByID(id);
            if (course == null)
                return NotFound();
            var grades = await _coursesService.GetCourseGradesAverage(id);
            return Ok(grades);
        }
    }
}
