using Microsoft.EntityFrameworkCore;
using StudentManagementSystemApi.Data;
using StudentManagementSystemApi.Dtos;
using StudentManagementSystemApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystemApi.Services
{
    public class EnrollmentService
    {
        private readonly AppDbContext _context;

        public EnrollmentService(AppDbContext context)
        {
            _context = context;
        }

        // ---------- CRUD ----------

        public async Task AddEnrollment(CreateEnrollmentRequest request)
        {
            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                EnrollmentDate = DateTime.Now,
            };
            await _context.Enrollments.AddAsync(enrollment);

            await _context.SaveChangesAsync();
           
        }

        public async Task<bool> IsEnrollmentExist(CreateEnrollmentRequest request)
        {
            return await _context.Enrollments.AnyAsync(e => e.StudentId == request.StudentId
              && e.CourseId == request.CourseId);

        }
        public async Task<bool> CourseExists(int courseId)
        {
            return await _context.Courses
                .AnyAsync(c => c.CourseId == courseId);
        }

        public async Task<bool> StudentExists(int studentId)
        {
            return await _context.Students
                .AnyAsync(s => s.StudentId == studentId);
        }

    }
}
