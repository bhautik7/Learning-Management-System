namespace LMS.API.DTOs
{
    public class ChatMessageDto
    {
        public string Message { get; set; } = string.Empty;
        public string Context { get; set; } = string.Empty; // Course content, module content, etc.
    }

    public class ChatResponseDto
    {
        public string Response { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class ChatRequestDto
    {
        public string Message { get; set; } = string.Empty;
        public int? CourseId { get; set; }
        public int? ModuleId { get; set; }
        public string? Context { get; set; }
    }
}
