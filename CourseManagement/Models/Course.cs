using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationInHours { get; set; }

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsDeleted { get; set; } = false;
        

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
      
    }
}
