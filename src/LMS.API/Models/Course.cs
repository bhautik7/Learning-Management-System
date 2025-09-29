using System.ComponentModel.DataAnnotations;

namespace LMS.API.Models
{
    public class Course
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? ThumbnailUrl { get; set; }
        
        [StringLength(500)]
        public string? VideoUrl { get; set; }
        
        [StringLength(500)]
        public string? DocumentUrl { get; set; }
        
        public int Duration { get; set; } // Duration in minutes
        
        public int TrainerId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual User Trainer { get; set; } = null!;
        public virtual ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public virtual ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
    }
}
