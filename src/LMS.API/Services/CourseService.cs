using Microsoft.EntityFrameworkCore;
using LMS.API.Data;
using LMS.API.DTOs;
using LMS.API.Models;

namespace LMS.API.Services
{
    public class CourseService : ICourseService
    {
        private readonly LMSDbContext _context;

        public CourseService(LMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<CourseDto>> GetAllCoursesAsync(int? userId = null)
        {
            var query = _context.Courses
                .Where(c => c.IsActive)
                .Include(c => c.Trainer)
                .Include(c => c.Enrollments);

            var courses = await query
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ThumbnailUrl = c.ThumbnailUrl,
                    VideoUrl = c.VideoUrl,
                    DocumentUrl = c.DocumentUrl,
                    Duration = c.Duration,
                    TrainerId = c.TrainerId,
                    TrainerName = c.Trainer.FirstName + " " + c.Trainer.LastName,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    IsActive = c.IsActive,
                    EnrolledCount = c.Enrollments.Count,
                    IsEnrolled = userId.HasValue ? c.Enrollments.Any(e => e.UserId == userId) : false,
                    ProgressPercentage = userId.HasValue ? 
                        c.Enrollments.Where(e => e.UserId == userId).Select(e => e.ProgressPercentage).FirstOrDefault() : 0,
                    IsCompleted = userId.HasValue ? 
                        c.Enrollments.Where(e => e.UserId == userId).Select(e => e.IsCompleted).FirstOrDefault() : false
                })
                .ToListAsync();

            return courses;
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int id, int? userId = null)
        {
            var course = await _context.Courses
                .Where(c => c.Id == id && c.IsActive)
                .Include(c => c.Trainer)
                .Include(c => c.Enrollments)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ThumbnailUrl = c.ThumbnailUrl,
                    VideoUrl = c.VideoUrl,
                    DocumentUrl = c.DocumentUrl,
                    Duration = c.Duration,
                    TrainerId = c.TrainerId,
                    TrainerName = c.Trainer.FirstName + " " + c.Trainer.LastName,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    IsActive = c.IsActive,
                    EnrolledCount = c.Enrollments.Count,
                    IsEnrolled = userId.HasValue ? c.Enrollments.Any(e => e.UserId == userId) : false,
                    ProgressPercentage = userId.HasValue ? 
                        c.Enrollments.Where(e => e.UserId == userId).Select(e => e.ProgressPercentage).FirstOrDefault() : 0,
                    IsCompleted = userId.HasValue ? 
                        c.Enrollments.Where(e => e.UserId == userId).Select(e => e.IsCompleted).FirstOrDefault() : false
                })
                .FirstOrDefaultAsync();

            return course;
        }

        public async Task<List<CourseDto>> GetCoursesByTrainerAsync(int trainerId)
        {
            var courses = await _context.Courses
                .Where(c => c.TrainerId == trainerId && c.IsActive)
                .Include(c => c.Trainer)
                .Include(c => c.Enrollments)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ThumbnailUrl = c.ThumbnailUrl,
                    VideoUrl = c.VideoUrl,
                    DocumentUrl = c.DocumentUrl,
                    Duration = c.Duration,
                    TrainerId = c.TrainerId,
                    TrainerName = c.Trainer.FirstName + " " + c.Trainer.LastName,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    IsActive = c.IsActive,
                    EnrolledCount = c.Enrollments.Count,
                    IsEnrolled = false,
                    ProgressPercentage = 0,
                    IsCompleted = false
                })
                .ToListAsync();

            return courses;
        }

        public async Task<List<CourseDto>> GetEnrolledCoursesAsync(int userId)
        {
            var courses = await _context.CourseEnrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course)
                .ThenInclude(c => c.Trainer)
                .Include(e => e.Course)
                .ThenInclude(c => c.Enrollments)
                .Select(e => new CourseDto
                {
                    Id = e.Course.Id,
                    Title = e.Course.Title,
                    Description = e.Course.Description,
                    ThumbnailUrl = e.Course.ThumbnailUrl,
                    VideoUrl = e.Course.VideoUrl,
                    DocumentUrl = e.Course.DocumentUrl,
                    Duration = e.Course.Duration,
                    TrainerId = e.Course.TrainerId,
                    TrainerName = e.Course.Trainer.FirstName + " " + e.Course.Trainer.LastName,
                    CreatedAt = e.Course.CreatedAt,
                    UpdatedAt = e.Course.UpdatedAt,
                    IsActive = e.Course.IsActive,
                    EnrolledCount = e.Course.Enrollments.Count,
                    IsEnrolled = true,
                    ProgressPercentage = e.ProgressPercentage,
                    IsCompleted = e.IsCompleted
                })
                .ToListAsync();

            return courses;
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto, int trainerId)
        {
            var course = new Course
            {
                Title = createCourseDto.Title,
                Description = createCourseDto.Description,
                ThumbnailUrl = createCourseDto.ThumbnailUrl,
                VideoUrl = createCourseDto.VideoUrl,
                DocumentUrl = createCourseDto.DocumentUrl,
                Duration = createCourseDto.Duration,
                TrainerId = trainerId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            var trainer = await _context.Users.FindAsync(trainerId);

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                ThumbnailUrl = course.ThumbnailUrl,
                VideoUrl = course.VideoUrl,
                DocumentUrl = course.DocumentUrl,
                Duration = course.Duration,
                TrainerId = course.TrainerId,
                TrainerName = trainer != null ? trainer.FirstName + " " + trainer.LastName : "",
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt,
                IsActive = course.IsActive,
                EnrolledCount = 0,
                IsEnrolled = false,
                ProgressPercentage = 0,
                IsCompleted = false
            };
        }

        public async Task<CourseDto> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto, int trainerId)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null || course.TrainerId != trainerId)
            {
                throw new ArgumentException("Course not found or access denied");
            }

            course.Title = updateCourseDto.Title;
            course.Description = updateCourseDto.Description;
            course.ThumbnailUrl = updateCourseDto.ThumbnailUrl;
            course.VideoUrl = updateCourseDto.VideoUrl;
            course.DocumentUrl = updateCourseDto.DocumentUrl;
            course.Duration = updateCourseDto.Duration;
            course.IsActive = updateCourseDto.IsActive;
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var trainer = await _context.Users.FindAsync(trainerId);
            var enrollments = await _context.CourseEnrollments.CountAsync(e => e.CourseId == id);

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                ThumbnailUrl = course.ThumbnailUrl,
                VideoUrl = course.VideoUrl,
                DocumentUrl = course.DocumentUrl,
                Duration = course.Duration,
                TrainerId = course.TrainerId,
                TrainerName = trainer != null ? trainer.FirstName + " " + trainer.LastName : "",
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt,
                IsActive = course.IsActive,
                EnrolledCount = enrollments,
                IsEnrolled = false,
                ProgressPercentage = 0,
                IsCompleted = false
            };
        }

        public async Task<bool> DeleteCourseAsync(int id, int trainerId)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null || course.TrainerId != trainerId)
            {
                return false;
            }

            course.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EnrollInCourseAsync(int userId, int courseId)
        {
            var existingEnrollment = await _context.CourseEnrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (existingEnrollment != null)
            {
                return false; // Already enrolled
            }

            var enrollment = new CourseEnrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrolledAt = DateTime.UtcNow,
                ProgressPercentage = 0,
                IsCompleted = false
            };

            _context.CourseEnrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UnenrollFromCourseAsync(int userId, int courseId)
        {
            var enrollment = await _context.CourseEnrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment == null)
            {
                return false;
            }

            _context.CourseEnrollments.Remove(enrollment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<CourseModuleDto>> GetCourseModulesAsync(int courseId, int? userId = null)
        {
            var modules = await _context.CourseModules
                .Where(m => m.CourseId == courseId)
                .OrderBy(m => m.Order)
                .Select(m => new CourseModuleDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Content = m.Content,
                    VideoUrl = m.VideoUrl,
                    DocumentUrl = m.DocumentUrl,
                    Order = m.Order,
                    Duration = m.Duration,
                    CourseId = m.CourseId,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt,
                    IsCompleted = userId.HasValue ? 
                        m.ModuleProgresses.Any(mp => mp.UserId == userId && mp.IsCompleted) : false
                })
                .ToListAsync();

            return modules;
        }

        public async Task<CourseModuleDto> CreateCourseModuleAsync(CreateCourseModuleDto createModuleDto, int courseId)
        {
            var module = new CourseModule
            {
                Title = createModuleDto.Title,
                Content = createModuleDto.Content,
                VideoUrl = createModuleDto.VideoUrl,
                DocumentUrl = createModuleDto.DocumentUrl,
                Order = createModuleDto.Order,
                Duration = createModuleDto.Duration,
                CourseId = courseId,
                CreatedAt = DateTime.UtcNow
            };

            _context.CourseModules.Add(module);
            await _context.SaveChangesAsync();

            return new CourseModuleDto
            {
                Id = module.Id,
                Title = module.Title,
                Content = module.Content,
                VideoUrl = module.VideoUrl,
                DocumentUrl = module.DocumentUrl,
                Order = module.Order,
                Duration = module.Duration,
                CourseId = module.CourseId,
                CreatedAt = module.CreatedAt,
                UpdatedAt = module.UpdatedAt,
                IsCompleted = false
            };
        }

        public async Task<CourseModuleDto> UpdateCourseModuleAsync(int id, CreateCourseModuleDto updateModuleDto)
        {
            var module = await _context.CourseModules.FindAsync(id);
            if (module == null)
            {
                throw new ArgumentException("Module not found");
            }

            module.Title = updateModuleDto.Title;
            module.Content = updateModuleDto.Content;
            module.VideoUrl = updateModuleDto.VideoUrl;
            module.DocumentUrl = updateModuleDto.DocumentUrl;
            module.Order = updateModuleDto.Order;
            module.Duration = updateModuleDto.Duration;
            module.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CourseModuleDto
            {
                Id = module.Id,
                Title = module.Title,
                Content = module.Content,
                VideoUrl = module.VideoUrl,
                DocumentUrl = module.DocumentUrl,
                Order = module.Order,
                Duration = module.Duration,
                CourseId = module.CourseId,
                CreatedAt = module.CreatedAt,
                UpdatedAt = module.UpdatedAt,
                IsCompleted = false
            };
        }

        public async Task<bool> DeleteCourseModuleAsync(int id)
        {
            var module = await _context.CourseModules.FindAsync(id);
            if (module == null)
            {
                return false;
            }

            _context.CourseModules.Remove(module);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateModuleProgressAsync(int userId, int moduleId, bool isCompleted, int timeSpent = 0)
        {
            var module = await _context.CourseModules
                .Include(m => m.Course)
                .FirstOrDefaultAsync(m => m.Id == moduleId);

            if (module == null)
            {
                return false;
            }

            var progress = await _context.ModuleProgresses
                .FirstOrDefaultAsync(mp => mp.UserId == userId && mp.ModuleId == moduleId);

            if (progress == null)
            {
                progress = new ModuleProgress
                {
                    UserId = userId,
                    CourseId = module.CourseId,
                    ModuleId = moduleId,
                    StartedAt = DateTime.UtcNow
                };
                _context.ModuleProgresses.Add(progress);
            }

            progress.IsCompleted = isCompleted;
            progress.TimeSpent += timeSpent;

            if (isCompleted && progress.CompletedAt == null)
            {
                progress.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            // Update course progress
            await UpdateCourseProgressAsync(userId, module.CourseId);

            return true;
        }

        public async Task<List<CourseEnrollmentDto>> GetCourseEnrollmentsAsync(int courseId)
        {
            var enrollments = await _context.CourseEnrollments
                .Where(e => e.CourseId == courseId)
                .Include(e => e.User)
                .Include(e => e.Course)
                .Select(e => new CourseEnrollmentDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    EnrolledAt = e.EnrolledAt,
                    CompletedAt = e.CompletedAt,
                    ProgressPercentage = e.ProgressPercentage,
                    IsCompleted = e.IsCompleted
                })
                .ToListAsync();

            return enrollments;
        }

        public async Task<List<CourseEnrollmentDto>> GetUserEnrollmentsAsync(int userId)
        {
            var enrollments = await _context.CourseEnrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.User)
                .Include(e => e.Course)
                .Select(e => new CourseEnrollmentDto
                {
                    Id = e.Id,
                    UserId = e.UserId,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    EnrolledAt = e.EnrolledAt,
                    CompletedAt = e.CompletedAt,
                    ProgressPercentage = e.ProgressPercentage,
                    IsCompleted = e.IsCompleted
                })
                .ToListAsync();

            return enrollments;
        }

        private async Task UpdateCourseProgressAsync(int userId, int courseId)
        {
            var enrollment = await _context.CourseEnrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment == null)
            {
                return;
            }

            var totalModules = await _context.CourseModules
                .CountAsync(m => m.CourseId == courseId);

            var completedModules = await _context.ModuleProgresses
                .CountAsync(mp => mp.UserId == userId && mp.CourseId == courseId && mp.IsCompleted);

            var progressPercentage = totalModules > 0 ? (double)completedModules / totalModules * 100 : 0;

            enrollment.ProgressPercentage = progressPercentage;
            enrollment.IsCompleted = progressPercentage >= 100;

            if (enrollment.IsCompleted && enrollment.CompletedAt == null)
            {
                enrollment.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }
    }
}
