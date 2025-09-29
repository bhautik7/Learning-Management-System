using LMS.API.DTOs;

namespace LMS.API.Services
{
    public interface IAIChatService
    {
        Task<ChatResponseDto> GetChatResponseAsync(ChatRequestDto chatRequest);
        Task<string> SummarizeCourseContentAsync(int courseId);
        Task<string> SummarizeModuleContentAsync(int moduleId);
        Task<string> GeneratePracticeQuizAsync(int courseId, int numberOfQuestions = 5);
    }
}
