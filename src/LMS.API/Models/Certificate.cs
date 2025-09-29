using System.ComponentModel.DataAnnotations;

namespace LMS.API.Models
{
    public class Certificate
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        public int CourseId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CertificateNumber { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string CourseTitle { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string UserFullName { get; set; } = string.Empty;
        
        public DateTime CompletedAt { get; set; }
        
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        
        [StringLength(500)]
        public string? FilePath { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}
