using System.ComponentModel.DataAnnotations;

namespace LMS.API.Models
{
    public class QuizAttempt
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        public int QuizId { get; set; }
        
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? CompletedAt { get; set; }
        
        public int Score { get; set; } = 0;
        
        public int TotalQuestions { get; set; } = 0;
        
        public double Percentage { get; set; } = 0.0;
        
        public bool IsPassed { get; set; } = false;
        
        public bool IsCompleted { get; set; } = false;
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Quiz Quiz { get; set; } = null!;
        public virtual ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();
    }
}
