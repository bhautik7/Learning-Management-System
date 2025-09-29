using LMS.API.DTOs;

namespace LMS.API.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllCoursesAsync(int? userId = null);
        Task<CourseDto?> GetCourseByIdAsync(int id, int? userId = null);
        Task<List<CourseDto>> GetCoursesByTrainerAsync(int trainerId);
        Task<List<CourseDto>> GetEnrolledCoursesAsync(int userId);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto, int trainerId);
        Task<CourseDto> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto, int trainerId);
        Task<bool> DeleteCourseAsync(int id, int trainerId);
        Task<bool> EnrollInCourseAsync(int userId, int courseId);
        Task<bool> UnenrollFromCourseAsync(int userId, int courseId);
        Task<List<CourseModuleDto>> GetCourseModulesAsync(int courseId, int? userId = null);
        Task<CourseModuleDto> CreateCourseModuleAsync(CreateCourseModuleDto createModuleDto, int courseId);
        Task<CourseModuleDto> UpdateCourseModuleAsync(int id, CreateCourseModuleDto updateModuleDto);
        Task<bool> DeleteCourseModuleAsync(int id);
        Task<bool> UpdateModuleProgressAsync(int userId, int moduleId, bool isCompleted, int timeSpent = 0);
        Task<List<CourseEnrollmentDto>> GetCourseEnrollmentsAsync(int courseId);
        Task<List<CourseEnrollmentDto>> GetUserEnrollmentsAsync(int userId);
    }
}
