using LMS.API.DTOs;

namespace LMS.API.Services
{
    public interface IQuizService
    {
        Task<List<QuizDto>> GetQuizzesByCourseAsync(int courseId);
        Task<QuizDto?> GetQuizByIdAsync(int id);
        Task<QuizDto> CreateQuizAsync(CreateQuizDto createQuizDto, int courseId);
        Task<QuizDto> UpdateQuizAsync(int id, CreateQuizDto updateQuizDto);
        Task<bool> DeleteQuizAsync(int id);
        Task<QuizAttemptDto> StartQuizAttemptAsync(int userId, int quizId);
        Task<QuizAttemptDto> SubmitQuizAttemptAsync(int attemptId, SubmitQuizDto submitQuizDto);
        Task<List<QuizAttemptDto>> GetUserQuizAttemptsAsync(int userId);
        Task<List<QuizAttemptDto>> GetQuizAttemptsAsync(int quizId);
        Task<QuizAttemptDto?> GetQuizAttemptByIdAsync(int attemptId);
    }
}
