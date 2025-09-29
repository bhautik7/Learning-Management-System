namespace LMS.API.DTOs
{
    public class CertificateDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }
        public DateTime IssuedAt { get; set; }
        public string? FilePath { get; set; }
        public string? DownloadUrl { get; set; }
    }

    public class GenerateCertificateDto
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }
    }
}
