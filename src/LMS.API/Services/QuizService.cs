using Microsoft.EntityFrameworkCore;
using LMS.API.Data;
using LMS.API.DTOs;
using LMS.API.Models;

namespace LMS.API.Services
{
    public class QuizService : IQuizService
    {
        private readonly LMSDbContext _context;

        public QuizService(LMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<QuizDto>> GetQuizzesByCourseAsync(int courseId)
        {
            var quizzes = await _context.Quizzes
                .Where(q => q.CourseId == courseId && q.IsActive)
                .Include(q => q.Course)
                .Include(q => q.Questions)
                .Select(q => new QuizDto
                {
                    Id = q.Id,
                    Title = q.Title,
                    Description = q.Description,
                    TimeLimit = q.TimeLimit,
                    PassingScore = q.PassingScore,
                    CourseId = q.CourseId,
                    CourseTitle = q.Course.Title,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt,
                    IsActive = q.IsActive,
                    Questions = q.Questions.Select(qu => new QuizQuestionDto
                    {
                        Id = qu.Id,
                        QuestionText = qu.QuestionText,
                        OptionA = qu.OptionA,
                        OptionB = qu.OptionB,
                        OptionC = qu.OptionC,
                        OptionD = qu.OptionD,
                        Points = qu.Points,
                        QuizId = qu.QuizId,
                        CreatedAt = qu.CreatedAt,
                        UpdatedAt = qu.UpdatedAt
                    }).ToList()
                })
                .ToListAsync();

            return quizzes;
        }

        public async Task<QuizDto?> GetQuizByIdAsync(int id)
        {
            var quiz = await _context.Quizzes
                .Where(q => q.Id == id && q.IsActive)
                .Include(q => q.Course)
                .Include(q => q.Questions)
                .Select(q => new QuizDto
                {
                    Id = q.Id,
                    Title = q.Title,
                    Description = q.Description,
                    TimeLimit = q.TimeLimit,
                    PassingScore = q.PassingScore,
                    CourseId = q.CourseId,
                    CourseTitle = q.Course.Title,
                    CreatedAt = q.CreatedAt,
                    UpdatedAt = q.UpdatedAt,
                    IsActive = q.IsActive,
                    Questions = q.Questions.Select(qu => new QuizQuestionDto
                    {
                        Id = qu.Id,
                        QuestionText = qu.QuestionText,
                        OptionA = qu.OptionA,
                        OptionB = qu.OptionB,
                        OptionC = qu.OptionC,
                        OptionD = qu.OptionD,
                        Points = qu.Points,
                        QuizId = qu.QuizId,
                        CreatedAt = qu.CreatedAt,
                        UpdatedAt = qu.UpdatedAt
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return quiz;
        }

        public async Task<QuizDto> CreateQuizAsync(CreateQuizDto createQuizDto, int courseId)
        {
            var quiz = new Quiz
            {
                Title = createQuizDto.Title,
                Description = createQuizDto.Description,
                TimeLimit = createQuizDto.TimeLimit,
                PassingScore = createQuizDto.PassingScore,
                CourseId = courseId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();

            // Add questions
            foreach (var questionDto in createQuizDto.Questions)
            {
                var question = new QuizQuestion
                {
                    QuestionText = questionDto.QuestionText,
                    OptionA = questionDto.OptionA,
                    OptionB = questionDto.OptionB,
                    OptionC = questionDto.OptionC,
                    OptionD = questionDto.OptionD,
                    CorrectAnswer = questionDto.CorrectAnswer,
                    Points = questionDto.Points,
                    QuizId = quiz.Id,
                    CreatedAt = DateTime.UtcNow
                };

                _context.QuizQuestions.Add(question);
            }

            await _context.SaveChangesAsync();

            var course = await _context.Courses.FindAsync(courseId);

            return new QuizDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                Description = quiz.Description,
                TimeLimit = quiz.TimeLimit,
                PassingScore = quiz.PassingScore,
                CourseId = quiz.CourseId,
                CourseTitle = course?.Title ?? "",
                CreatedAt = quiz.CreatedAt,
                UpdatedAt = quiz.UpdatedAt,
                IsActive = quiz.IsActive,
                Questions = createQuizDto.Questions.Select(q => new QuizQuestionDto
                {
                    Id = 0, // Will be set after save
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    Points = q.Points,
                    QuizId = quiz.Id,
                    CreatedAt = DateTime.UtcNow
                }).ToList()
            };
        }

        public async Task<QuizDto> UpdateQuizAsync(int id, CreateQuizDto updateQuizDto)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
            {
                throw new ArgumentException("Quiz not found");
            }

            quiz.Title = updateQuizDto.Title;
            quiz.Description = updateQuizDto.Description;
            quiz.TimeLimit = updateQuizDto.TimeLimit;
            quiz.PassingScore = updateQuizDto.PassingScore;
            quiz.UpdatedAt = DateTime.UtcNow;

            // Update questions
            var existingQuestions = await _context.QuizQuestions
                .Where(q => q.QuizId == id)
                .ToListAsync();

            _context.QuizQuestions.RemoveRange(existingQuestions);

            foreach (var questionDto in updateQuizDto.Questions)
            {
                var question = new QuizQuestion
                {
                    QuestionText = questionDto.QuestionText,
                    OptionA = questionDto.OptionA,
                    OptionB = questionDto.OptionB,
                    OptionC = questionDto.OptionC,
                    OptionD = questionDto.OptionD,
                    CorrectAnswer = questionDto.CorrectAnswer,
                    Points = questionDto.Points,
                    QuizId = id,
                    CreatedAt = DateTime.UtcNow
                };

                _context.QuizQuestions.Add(question);
            }

            await _context.SaveChangesAsync();

            var course = await _context.Courses.FindAsync(quiz.CourseId);

            return new QuizDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                Description = quiz.Description,
                TimeLimit = quiz.TimeLimit,
                PassingScore = quiz.PassingScore,
                CourseId = quiz.CourseId,
                CourseTitle = course?.Title ?? "",
                CreatedAt = quiz.CreatedAt,
                UpdatedAt = quiz.UpdatedAt,
                IsActive = quiz.IsActive,
                Questions = updateQuizDto.Questions.Select(q => new QuizQuestionDto
                {
                    Id = 0, // Will be set after save
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    Points = q.Points,
                    QuizId = quiz.Id,
                    CreatedAt = DateTime.UtcNow
                }).ToList()
            };
        }

        public async Task<bool> DeleteQuizAsync(int id)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
            {
                return false;
            }

            quiz.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<QuizAttemptDto> StartQuizAttemptAsync(int userId, int quizId)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == quizId && q.IsActive);

            if (quiz == null)
            {
                throw new ArgumentException("Quiz not found");
            }

            var attempt = new QuizAttempt
            {
                UserId = userId,
                QuizId = quizId,
                StartedAt = DateTime.UtcNow,
                TotalQuestions = quiz.Questions.Count,
                IsCompleted = false
            };

            _context.QuizAttempts.Add(attempt);
            await _context.SaveChangesAsync();

            return new QuizAttemptDto
            {
                Id = attempt.Id,
                UserId = attempt.UserId,
                QuizId = attempt.QuizId,
                QuizTitle = quiz.Title,
                StartedAt = attempt.StartedAt,
                CompletedAt = attempt.CompletedAt,
                Score = attempt.Score,
                TotalQuestions = attempt.TotalQuestions,
                Percentage = attempt.Percentage,
                IsPassed = attempt.IsPassed,
                IsCompleted = attempt.IsCompleted,
                Answers = new List<QuizAnswerDto>()
            };
        }

        public async Task<QuizAttemptDto> SubmitQuizAttemptAsync(int attemptId, SubmitQuizDto submitQuizDto)
        {
            var attempt = await _context.QuizAttempts
                .Include(qa => qa.Quiz)
                .ThenInclude(q => q.Questions)
                .FirstOrDefaultAsync(qa => qa.Id == attemptId);

            if (attempt == null)
            {
                throw new ArgumentException("Quiz attempt not found");
            }

            if (attempt.IsCompleted)
            {
                throw new InvalidOperationException("Quiz attempt already completed");
            }

            var questions = attempt.Quiz.Questions.ToList();
            var totalScore = 0;
            var correctAnswers = 0;

            // Process each answer
            foreach (var answerSubmission in submitQuizDto.Answers)
            {
                var question = questions.FirstOrDefault(q => q.Id == answerSubmission.QuestionId);
                if (question == null)
                {
                    continue;
                }

                var isCorrect = answerSubmission.SelectedAnswer == question.CorrectAnswer;
                var points = isCorrect ? question.Points : 0;

                if (isCorrect)
                {
                    correctAnswers++;
                    totalScore += points;
                }

                var answer = new QuizAnswer
                {
                    QuizAttemptId = attemptId,
                    QuestionId = answerSubmission.QuestionId,
                    SelectedAnswer = answerSubmission.SelectedAnswer,
                    IsCorrect = isCorrect,
                    Points = points,
                    AnsweredAt = DateTime.UtcNow
                };

                _context.QuizAnswers.Add(answer);
            }

            // Update attempt
            attempt.Score = totalScore;
            attempt.Percentage = questions.Count > 0 ? (double)correctAnswers / questions.Count * 100 : 0;
            attempt.IsPassed = attempt.Percentage >= attempt.Quiz.PassingScore;
            attempt.IsCompleted = true;
            attempt.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Get the answers with question details
            var answers = await _context.QuizAnswers
                .Where(qa => qa.QuizAttemptId == attemptId)
                .Include(qa => qa.Question)
                .Select(qa => new QuizAnswerDto
                {
                    Id = qa.Id,
                    QuestionId = qa.QuestionId,
                    QuestionText = qa.Question.QuestionText,
                    SelectedAnswer = qa.SelectedAnswer,
                    CorrectAnswer = qa.Question.CorrectAnswer,
                    IsCorrect = qa.IsCorrect,
                    Points = qa.Points,
                    AnsweredAt = qa.AnsweredAt
                })
                .ToListAsync();

            return new QuizAttemptDto
            {
                Id = attempt.Id,
                UserId = attempt.UserId,
                QuizId = attempt.QuizId,
                QuizTitle = attempt.Quiz.Title,
                StartedAt = attempt.StartedAt,
                CompletedAt = attempt.CompletedAt,
                Score = attempt.Score,
                TotalQuestions = attempt.TotalQuestions,
                Percentage = attempt.Percentage,
                IsPassed = attempt.IsPassed,
                IsCompleted = attempt.IsCompleted,
                Answers = answers
            };
        }

        public async Task<List<QuizAttemptDto>> GetUserQuizAttemptsAsync(int userId)
        {
            var attempts = await _context.QuizAttempts
                .Where(qa => qa.UserId == userId)
                .Include(qa => qa.Quiz)
                .ThenInclude(q => q.Course)
                .Select(qa => new QuizAttemptDto
                {
                    Id = qa.Id,
                    UserId = qa.UserId,
                    QuizId = qa.QuizId,
                    QuizTitle = qa.Quiz.Title,
                    StartedAt = qa.StartedAt,
                    CompletedAt = qa.CompletedAt,
                    Score = qa.Score,
                    TotalQuestions = qa.TotalQuestions,
                    Percentage = qa.Percentage,
                    IsPassed = qa.IsPassed,
                    IsCompleted = qa.IsCompleted,
                    Answers = new List<QuizAnswerDto>()
                })
                .OrderByDescending(qa => qa.StartedAt)
                .ToListAsync();

            return attempts;
        }

        public async Task<List<QuizAttemptDto>> GetQuizAttemptsAsync(int quizId)
        {
            var attempts = await _context.QuizAttempts
                .Where(qa => qa.QuizId == quizId)
                .Include(qa => qa.User)
                .Select(qa => new QuizAttemptDto
                {
                    Id = qa.Id,
                    UserId = qa.UserId,
                    QuizId = qa.QuizId,
                    QuizTitle = qa.Quiz.Title,
                    StartedAt = qa.StartedAt,
                    CompletedAt = qa.CompletedAt,
                    Score = qa.Score,
                    TotalQuestions = qa.TotalQuestions,
                    Percentage = qa.Percentage,
                    IsPassed = qa.IsPassed,
                    IsCompleted = qa.IsCompleted,
                    Answers = new List<QuizAnswerDto>()
                })
                .OrderByDescending(qa => qa.StartedAt)
                .ToListAsync();

            return attempts;
        }

        public async Task<QuizAttemptDto?> GetQuizAttemptByIdAsync(int attemptId)
        {
            var attempt = await _context.QuizAttempts
                .Where(qa => qa.Id == attemptId)
                .Include(qa => qa.Quiz)
                .Include(qa => qa.QuizAnswers)
                .ThenInclude(qa => qa.Question)
                .Select(qa => new QuizAttemptDto
                {
                    Id = qa.Id,
                    UserId = qa.UserId,
                    QuizId = qa.QuizId,
                    QuizTitle = qa.Quiz.Title,
                    StartedAt = qa.StartedAt,
                    CompletedAt = qa.CompletedAt,
                    Score = qa.Score,
                    TotalQuestions = qa.TotalQuestions,
                    Percentage = qa.Percentage,
                    IsPassed = qa.IsPassed,
                    IsCompleted = qa.IsCompleted,
                    Answers = qa.QuizAnswers.Select(qa => new QuizAnswerDto
                    {
                        Id = qa.Id,
                        QuestionId = qa.QuestionId,
                        QuestionText = qa.Question.QuestionText,
                        SelectedAnswer = qa.SelectedAnswer,
                        CorrectAnswer = qa.Question.CorrectAnswer,
                        IsCorrect = qa.IsCorrect,
                        Points = qa.Points,
                        AnsweredAt = qa.AnsweredAt
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return attempt;
        }
    }
}
