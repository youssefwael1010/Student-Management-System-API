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
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.CourseId);

            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.ToTable("Courses");

            builder.HasData(LoadCourseData());

        }

        private List<Course> LoadCourseData()
        {
            return new List<Course>
         {
        new Course
        {
            CourseId = 1,
            Title = "C# Programming",
            Credits = 3,
            Description = "Introduction to C# programming"
        },
        new Course
        {
            CourseId = 2,
            Title = "Database Systems",
            Credits = 3,
            Description = "Introduction to relational databases"
        },
        new Course
        {
            CourseId = 3,
            Title = "Entity Framework Core",
            Credits = 3,
            Description = "Working with EF Core and databases"
        }
    };
        }
    }
}
