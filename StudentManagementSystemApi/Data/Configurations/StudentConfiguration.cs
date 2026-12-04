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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.StudentId);

            builder.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(s => s.Email)
                .IsUnique();


            builder.ToTable("Students");

            builder.HasData(LoadStudentData());
        }


        private List<Student> LoadStudentData()
        {
            return new List<Student>
                {
                    new Student
                    {
                        StudentId = 1,
                        FullName = "Ahmed Ali",
                        Email = "ahmed.ali@example.com",
                        DateOfBirth = new DateTime(2003, 5, 10),
                        EnrollmentDate = new DateTime(2025, 9, 1)
                    },
                    new Student
                    {
                        StudentId = 2,
                        FullName = "Sara Mohamed",
                        Email = "sara.mohamed@example.com",
                        DateOfBirth = new DateTime(2004, 2, 15),
                        EnrollmentDate = new DateTime(2025, 9, 1)
                    },
                    new Student
                    {
                        StudentId = 3,
                        FullName = "Omar Hassan",
                        Email = "omar.hassan@example.com",
                        DateOfBirth = new DateTime(2003, 11, 20),
                        EnrollmentDate = new DateTime(2025, 9, 2)
                    }
            };
        }

    }

}
