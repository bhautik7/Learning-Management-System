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
    public class ChatController : ControllerBase
    {
        private readonly IAIChatService _aiChatService;

        public ChatController(IAIChatService aiChatService)
        {
            _aiChatService = aiChatService;
        }

        [HttpPost("message")]
        public async Task<ActionResult<ChatResponseDto>> SendMessage([FromBody] ChatRequestDto chatRequest)
        {
            try
            {
                var response = await _aiChatService.GetChatResponseAsync(chatRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your message." });
            }
        }

        [HttpPost("summarize/course/{courseId}")]
        public async Task<ActionResult<string>> SummarizeCourse(int courseId)
        {
            try
            {
                var summary = await _aiChatService.SummarizeCourseContentAsync(courseId);
                return Ok(new { summary });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while generating course summary." });
            }
        }

        [HttpPost("summarize/module/{moduleId}")]
        public async Task<ActionResult<string>> SummarizeModule(int moduleId)
        {
            try
            {
                var summary = await _aiChatService.SummarizeModuleContentAsync(moduleId);
                return Ok(new { summary });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while generating module summary." });
            }
        }

        [HttpPost("practice-quiz/course/{courseId}")]
        public async Task<ActionResult<string>> GeneratePracticeQuiz(int courseId, [FromBody] PracticeQuizRequestDto request)
        {
            try
            {
                var quiz = await _aiChatService.GeneratePracticeQuizAsync(courseId, request.NumberOfQuestions);
                return Ok(new { quiz });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while generating practice quiz." });
            }
        }
    }

    public class PracticeQuizRequestDto
    {
        public int NumberOfQuestions { get; set; } = 5;
    }
}
