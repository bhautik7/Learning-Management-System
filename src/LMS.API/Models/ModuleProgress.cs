namespace LMS.API.Models
{
    public class ModuleProgress
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        public int CourseId { get; set; }
        
        public int ModuleId { get; set; }
        
        public bool IsCompleted { get; set; } = false;
        
        public DateTime? StartedAt { get; set; }
        
        public DateTime? CompletedAt { get; set; }
        
        public int TimeSpent { get; set; } = 0; // Time spent in minutes
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
        public virtual CourseModule Module { get; set; } = null!;
    }
}
