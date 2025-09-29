using System.ComponentModel.DataAnnotations;

namespace LMS.API.Models
{
    public class CourseEnrollment
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        public int CourseId { get; set; }
        
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? CompletedAt { get; set; }
        
        public double ProgressPercentage { get; set; } = 0.0;
        
        public bool IsCompleted { get; set; } = false;
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
        public virtual ICollection<ModuleProgress> ModuleProgresses { get; set; } = new List<ModuleProgress>();
    }
}
