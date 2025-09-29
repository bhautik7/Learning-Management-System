using System.ComponentModel.DataAnnotations;

namespace LMS.API.Models
{
    public class QuizQuestion
    {
        public int Id { get; set; }
        
        [Required]
        public string QuestionText { get; set; } = string.Empty;
        
        [Required]
        public string OptionA { get; set; } = string.Empty;
        
        [Required]
        public string OptionB { get; set; } = string.Empty;
        
        [Required]
        public string OptionC { get; set; } = string.Empty;
        
        [Required]
        public string OptionD { get; set; } = string.Empty;
        
        [Required]
        public string CorrectAnswer { get; set; } = string.Empty; // A, B, C, or D
        
        public int Points { get; set; } = 1;
        
        public int QuizId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual Quiz Quiz { get; set; } = null!;
        public virtual ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();
    }
}
