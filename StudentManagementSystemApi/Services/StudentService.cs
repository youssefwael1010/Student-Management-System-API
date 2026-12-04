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
    public class StudentService
    {

        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> EnsureEmailIsUnique(string email,int? excludingStudentId = null)
        {
           return !await _context.Students
                .AsNoTracking()
                .IgnoreQueryFilters() // not leaving out deleted students
                .AnyAsync(s => s.Email.ToLower() == email.ToLower());
        }


        public async Task <bool> EmailExists(string email,int id =0)
        {
            return await _context.Students
                .AsNoTracking()
                .AnyAsync(s => s.Email.ToLower() == email.ToLower() && s.StudentId != id);
        }
        
        // ---------- CRUD ------

        public async Task<List<StudentResponse>> GetAll()
        {
            return await _context.Students.AsNoTracking().Select(s => new StudentResponse
            {
                Id = s.StudentId,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                EnrollmentDate = s.EnrollmentDate
            }).ToListAsync();
        }
        public async Task<StudentResponse> GetStudentByID(int studentId)
        {
         

            var student = await _context.Students.AsNoTracking()
                .Where(s => s.StudentId == studentId)
                .Select(s => new StudentResponse
                {
                    Id = s.StudentId,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth,
                    EnrollmentDate = s.EnrollmentDate
                }).FirstOrDefaultAsync();

            return student;
        }
        public async Task<List<StudentResponse>> GetStudentByName(string name)
        {
            var student = await _context.Students.AsNoTracking()
                .Where(s => s.FullName.ToLower().Contains(name.ToLower()))
                .Select(s => new StudentResponse
                {
                    Id = s.StudentId,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth,
                    EnrollmentDate = s.EnrollmentDate
                }).ToListAsync();


            return student;
        }
        public async Task AddStudent(Student student)
        {

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            
        }
        public async Task UpdateStudent(Student upadate,Student student)
        {

            student.FullName = upadate.FullName;
            student.Email = upadate.Email;
            student.DateOfBirth = upadate.DateOfBirth;
            student.EnrollmentDate = upadate.EnrollmentDate;

            await _context.SaveChangesAsync();
           
        }

        public async Task<List<StudentCourseResponse>> GetStudentCourse(int studentId)
        {

            return await _context.Enrollments
                .AsNoTracking()
                .Where(s => s.StudentId == studentId)
                .Select(s => new StudentCourseResponse
                {
                    CourseId = s.CourseId,
                    CourseName = s.Course.Title,
                    Grade = s.Grade,
                }).ToListAsync();
        }

        public async Task<Student> FindStudent(int studentId)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId);
        }

        public async Task<bool> DeleteStudent(int studentId)
        {

            var student = await FindStudent(studentId);
            if (student is null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
