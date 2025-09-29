namespace LMS.API.Models
{
    public class QuizAnswer
    {
        public int Id { get; set; }
        
        public int QuizAttemptId { get; set; }
        
        public int QuestionId { get; set; }
        
        public string SelectedAnswer { get; set; } = string.Empty; // A, B, C, or D
        
        public bool IsCorrect { get; set; } = false;
        
        public int Points { get; set; } = 0;
        
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual QuizAttempt QuizAttempt { get; set; } = null!;
        public virtual QuizQuestion Question { get; set; } = null!;
    }
}
