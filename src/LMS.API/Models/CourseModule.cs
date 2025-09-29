using System.ComponentModel.DataAnnotations;

namespace LMS.API.Models
{
    public class CourseModule
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? VideoUrl { get; set; }
        
        [StringLength(500)]
        public string? DocumentUrl { get; set; }
        
        public int Order { get; set; }
        
        public int Duration { get; set; } // Duration in minutes
        
        public int CourseId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual Course Course { get; set; } = null!;
        public virtual ICollection<ModuleProgress> ModuleProgresses { get; set; } = new List<ModuleProgress>();
    }
}
