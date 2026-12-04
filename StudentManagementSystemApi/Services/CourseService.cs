using Microsoft.EntityFrameworkCore;
using StudentManagementSystemApi.Data;
using StudentManagementSystemApi.Dtos;
using StudentManagementSystemApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace StudentManagementSystemApiApi.Services
{
    public class CourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }


        // ---------- CRUD ----------

        public async Task<CourseResponse> GetCourseByID(int courseId, bool asNoTracking = true)
        {
            //ValidateId(courseId);

            return await _context.Courses.AsNoTracking()
                .Where(s => s.CourseId == courseId)
                .Select(s => new CourseResponse
                {
                    Id = s.CourseId,
                    Name = s.Title,
                    Description = s.Description,
                    Credits = s.Credits
                }).FirstOrDefaultAsync();

             
        }
        public async Task AddCourse(Course course)
        {

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            
        }
        public async Task<Course> FindCourse(int CourseId)
        {
            return await _context.Courses.FirstOrDefaultAsync(s => s.CourseId == CourseId);
        }
        public async Task<bool> DeleteCourse(int courseId)
        {
           

            var course = await FindCourse(courseId);
            if (course is null)
                return false;

            var hasEnrollments = await _context.Enrollments.AnyAsync(e => e.CourseId == courseId);
            if (hasEnrollments)
                return false; // Cannot delete a course that has enrollments


            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<StudentResponse>> GetCourseStudents(int id)
        {
            return await _context.Enrollments.Where(e => e.CourseId == id)
                .Select(e => new StudentResponse
                {
                    Id = e.StudentId,
                    FullName = e.Student.FullName,
                    DateOfBirth = e.Student.DateOfBirth,
                    EnrollmentDate = e.Student.EnrollmentDate,
                    Email = e.Student.Email
                }).ToListAsync();
        }
        public async Task<double?> GetCourseGradesAverage(int id)
        {
            return await _context.Enrollments.
                  Where(e => e.CourseId == id && e.Grade != null).
                  AverageAsync(e => (double?)e.Grade);
        }

    }
}
