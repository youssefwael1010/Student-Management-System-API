
using Microsoft.EntityFrameworkCore;
using StudentManagementSystemApi.Data;
using StudentManagementSystemApi.Middleware;
using StudentManagementSystemApi.Services;
using StudentManagementSystemApiApi.Services;

namespace StudentManagementSystemApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            

            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
        builder.Configuration.GetConnectionString("constr")));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<StudentService>();
            builder.Services.AddScoped<CourseService>();
            builder.Services.AddScoped<EnrollmentService>();
            builder.Services.AddProblemDetails();

            var app = builder.Build();
            app.UseExceptionHandler();
            app.UseMiddleware<RequestLoggingMiddleware>();



            if (app.Environment.IsDevelopment())
            {
               
            }

            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
