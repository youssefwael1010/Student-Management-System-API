using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemApi.Dtos
{
    public class CourseResponse
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        public int Credits { get; set; }

        [MaxLength(300)]
        public string Description { get; set; } = string.Empty;

    }
}
