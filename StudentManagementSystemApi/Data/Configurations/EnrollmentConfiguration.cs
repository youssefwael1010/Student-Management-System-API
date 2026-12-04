using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementSystemApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystemApi.Data.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {

            builder.HasKey(e => new { e.StudentId, e.CourseId });

            builder.Property(e => e.Grade)
                .IsRequired(false);

            // Deleting a Student deletes  their enrollments 

            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Deleting a Course is restricted while it still has enrollments.

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("Enrollments");
            builder.HasData(LoadEnrollmentData());

        }


        private List<Enrollment> LoadEnrollmentData()
        {
            return new List<Enrollment>
    {
        new Enrollment
        {
            StudentId = 1,
            CourseId = 1,
            EnrollmentDate = new DateTime(2025, 9, 5),
            Grade = 85
        },
        new Enrollment
        {
            StudentId = 1,
            CourseId = 2,
            EnrollmentDate = new DateTime(2025, 9, 5),
            Grade = 90
        },
        new Enrollment
        {
            StudentId = 2,
            CourseId = 1,
            EnrollmentDate = new DateTime(2025, 9, 6),
            Grade = 78
        },
        new Enrollment
        {
            StudentId = 2,
            CourseId = 3,
            EnrollmentDate = new DateTime(2025, 9, 6),
            Grade = null
        },
        new Enrollment
        {
            StudentId = 3,
            CourseId = 2,
            EnrollmentDate = new DateTime(2025, 9, 7),
            Grade = 88
        }
    };
        }
    }
}
