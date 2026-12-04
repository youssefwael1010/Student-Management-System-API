using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystemApi.Dtos;
using StudentManagementSystemApi.Entities;
using StudentManagementSystemApi.Services;

namespace StudentManagementSystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {

        private readonly EnrollmentService _enrollmentService;
        public EnrollmentsController(EnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateEnrollment(CreateEnrollmentRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var IsStudentExist = await _enrollmentService.StudentExists(request.StudentId);
            var IsCourseExist = await _enrollmentService.CourseExists(request.CourseId);

            if (IsStudentExist || IsCourseExist)
            {
                return NotFound();
            }

            var IsEnrollmentExist = await _enrollmentService.IsEnrollmentExist(request);
            if (IsEnrollmentExist)
            {
                return Conflict("\"student already enrolled.");
            }


            await _enrollmentService.AddEnrollment(request);
            return Created();
        }
    }
}
