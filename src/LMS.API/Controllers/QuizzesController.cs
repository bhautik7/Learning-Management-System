using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LMS.API.DTOs;
using LMS.API.Services;
using System.Security.Claims;

namespace LMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<List<QuizDto>>> GetQuizzesByCourse(int courseId)
        {
            try
            {
                var quizzes = await _quizService.GetQuizzesByCourseAsync(courseId);
                return Ok(quizzes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving quizzes." });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuizDto>> GetQuiz(int id)
        {
            try
            {
                var quiz = await _quizService.GetQuizByIdAsync(id);
                
                if (quiz == null)
                {
                    return NotFound(new { message = "Quiz not found." });
                }

                return Ok(quiz);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the quiz." });
            }
        }

        [HttpPost("course/{courseId}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<QuizDto>> CreateQuiz(int courseId, [FromBody] CreateQuizDto createQuizDto)
        {
            try
            {
                var quiz = await _quizService.CreateQuizAsync(createQuizDto, courseId);
                return CreatedAtAction(nameof(GetQuiz), new { id = quiz.Id }, quiz);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the quiz." });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<QuizDto>> UpdateQuiz(int id, [FromBody] CreateQuizDto updateQuizDto)
        {
            try
            {
                var quiz = await _quizService.UpdateQuizAsync(id, updateQuizDto);
                return Ok(quiz);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the quiz." });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult> DeleteQuiz(int id)
        {
            try
            {
                var success = await _quizService.DeleteQuizAsync(id);
                
                if (!success)
                {
                    return NotFound(new { message = "Quiz not found." });
                }

                return Ok(new { message = "Quiz deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the quiz." });
            }
        }

        [HttpPost("{id}/start")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult<QuizAttemptDto>> StartQuiz(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var attempt = await _quizService.StartQuizAttemptAsync(currentUserId, id);
                return Ok(attempt);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while starting the quiz." });
            }
        }

        [HttpPost("attempts/{attemptId}/submit")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult<QuizAttemptDto>> SubmitQuiz(int attemptId, [FromBody] SubmitQuizDto submitQuizDto)
        {
            try
            {
                var attempt = await _quizService.SubmitQuizAttemptAsync(attemptId, submitQuizDto);
                return Ok(attempt);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while submitting the quiz." });
            }
        }

        [HttpGet("my-attempts")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult<List<QuizAttemptDto>>> GetMyQuizAttempts()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var attempts = await _quizService.GetUserQuizAttemptsAsync(currentUserId);
                return Ok(attempts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving quiz attempts." });
            }
        }

        [HttpGet("{id}/attempts")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<List<QuizAttemptDto>>> GetQuizAttempts(int id)
        {
            try
            {
                var attempts = await _quizService.GetQuizAttemptsAsync(id);
                return Ok(attempts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving quiz attempts." });
            }
        }

        [HttpGet("attempts/{attemptId}")]
        [Authorize(Roles = "Trainee,Admin,Trainer")]
        public async Task<ActionResult<QuizAttemptDto>> GetQuizAttempt(int attemptId)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                var attempt = await _quizService.GetQuizAttemptByIdAsync(attemptId);
                
                if (attempt == null)
                {
                    return NotFound(new { message = "Quiz attempt not found." });
                }

                // Users can only view their own attempts unless they are admin/trainer
                if (currentUserRole != "Admin" && currentUserRole != "Trainer" && attempt.UserId != currentUserId)
                {
                    return Forbid();
                }

                return Ok(attempt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the quiz attempt." });
            }
        }
    }
}
