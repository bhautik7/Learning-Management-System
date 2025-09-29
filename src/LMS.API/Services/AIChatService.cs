using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using LMS.API.Data;
using LMS.API.DTOs;

namespace LMS.API.Services
{
    public class AIChatService : IAIChatService
    {
        private readonly LMSDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public AIChatService(LMSDbContext context, IConfiguration configuration, HttpClient httpClient)
        {
            _context = context;
            _configuration = configuration;
            _httpClient = httpClient;
            // TODO: Add rate limiting for OpenAI API calls to prevent abuse
        }

        public async Task<ChatResponseDto> GetChatResponseAsync(ChatRequestDto chatRequest)
        {
            try
            {
                var openAiApiKey = _configuration["OpenAI:ApiKey"];
                if (string.IsNullOrEmpty(openAiApiKey))
                {
                    return new ChatResponseDto
                    {
                        Response = "AI service is not configured. Please contact your administrator.",
                        IsSuccess = false,
                        ErrorMessage = "OpenAI API key not configured"
                    };
                }

                var systemPrompt = await BuildSystemPromptAsync(chatRequest);
                var userMessage = chatRequest.Message;

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userMessage }
                    },
                    max_tokens = 500,
                    temperature = 0.7
                    // TODO: Make max_tokens and temperature configurable per request
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAiApiKey}");

                var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(responseContent);
                    var root = doc.RootElement;
                    
                    if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                    {
                        var firstChoice = choices[0];
                        if (firstChoice.TryGetProperty("message", out var message) &&
                            message.TryGetProperty("content", out var aiResponse))
                        {
                            return new ChatResponseDto
                            {
                                Response = aiResponse.GetString() ?? "No response generated",
                                IsSuccess = true
                            };
                        }
                    }
                }

                return new ChatResponseDto
                {
                    Response = "Sorry, I couldn't generate a response at the moment. Please try again later.",
                    IsSuccess = false,
                    ErrorMessage = $"API Error: {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new ChatResponseDto
                {
                    Response = "An error occurred while processing your request.",
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        public async Task<string> SummarizeCourseContentAsync(int courseId)
        {
            var course = await _context.Courses
                .Include(c => c.Modules)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                return "Course not found.";
            }

            var courseContent = $"Course: {course.Title}\nDescription: {course.Description}\n\nModules:\n";
            
            foreach (var module in course.Modules.OrderBy(m => m.Order))
            {
                courseContent += $"- {module.Title}: {module.Content}\n";
            }

            var chatRequest = new ChatRequestDto
            {
                Message = "Please provide a comprehensive summary of this course content, highlighting key learning objectives and main topics covered.",
                CourseId = courseId,
                Context = courseContent
            };

            var response = await GetChatResponseAsync(chatRequest);
            return response.Response;
        }

        public async Task<string> SummarizeModuleContentAsync(int moduleId)
        {
            var module = await _context.CourseModules
                .Include(m => m.Course)
                .FirstOrDefaultAsync(m => m.Id == moduleId);

            if (module == null)
            {
                return "Module not found.";
            }

            var moduleContent = $"Module: {module.Title}\nContent: {module.Content}\nCourse: {module.Course.Title}";

            var chatRequest = new ChatRequestDto
            {
                Message = "Please provide a detailed summary of this module content, explaining the key concepts and learning outcomes.",
                ModuleId = moduleId,
                Context = moduleContent
            };

            var response = await GetChatResponseAsync(chatRequest);
            return response.Response;
        }

        public async Task<string> GeneratePracticeQuizAsync(int courseId, int numberOfQuestions = 5)
        {
            var course = await _context.Courses
                .Include(c => c.Modules)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                return "Course not found.";
            }

            var courseContent = $"Course: {course.Title}\nDescription: {course.Description}\n\nModules:\n";
            
            foreach (var module in course.Modules.OrderBy(m => m.Order))
            {
                courseContent += $"- {module.Title}: {module.Content}\n";
            }

            var chatRequest = new ChatRequestDto
            {
                Message = $"Generate {numberOfQuestions} practice quiz questions based on this course content. Format each question with 4 multiple choice options (A, B, C, D) and indicate the correct answer. Focus on key concepts and important details.",
                CourseId = courseId,
                Context = courseContent
            };

            var response = await GetChatResponseAsync(chatRequest);
            return response.Response;
        }

        private async Task<string> BuildSystemPromptAsync(ChatRequestDto chatRequest)
        {
            var systemPrompt = new StringBuilder();
            
            systemPrompt.AppendLine("You are an AI assistant for a Learning Management System (LMS). Your role is to help students and instructors with course-related questions, provide summaries, and assist with learning activities.");
            
            systemPrompt.AppendLine("\nGuidelines:");
            systemPrompt.AppendLine("- Provide helpful, accurate, and educational responses");
            systemPrompt.AppendLine("- If asked about course content, refer to the provided context");
            systemPrompt.AppendLine("- Be encouraging and supportive in your responses");
            systemPrompt.AppendLine("- If you don't know something, admit it and suggest how the user can find the information");
            systemPrompt.AppendLine("- Keep responses concise but comprehensive");
            
            if (chatRequest.CourseId.HasValue)
            {
                var course = await _context.Courses
                    .Include(c => c.Modules)
                    .FirstOrDefaultAsync(c => c.Id == chatRequest.CourseId);
                
                if (course != null)
                {
                    systemPrompt.AppendLine($"\nCurrent Course Context: {course.Title}");
                    systemPrompt.AppendLine($"Description: {course.Description}");
                    
                    if (course.Modules.Any())
                    {
                        systemPrompt.AppendLine("\nCourse Modules:");
                        foreach (var module in course.Modules.OrderBy(m => m.Order))
                        {
                            systemPrompt.AppendLine($"- {module.Title}");
                        }
                    }
                }
            }
            
            if (!string.IsNullOrEmpty(chatRequest.Context))
            {
                systemPrompt.AppendLine($"\nAdditional Context:\n{chatRequest.Context}");
            }
            
            return systemPrompt.ToString();
        }
    }
}
