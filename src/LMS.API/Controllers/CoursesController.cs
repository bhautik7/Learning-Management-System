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
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CourseDto>>> GetAllCourses()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var courses = await _courseService.GetAllCoursesAsync(currentUserId);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving courses." });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetCourse(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var course = await _courseService.GetCourseByIdAsync(id, currentUserId);
                
                if (course == null)
                {
                    return NotFound(new { message = "Course not found." });
                }

                return Ok(course);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the course." });
            }
        }

        [HttpGet("my-courses")]
        public async Task<ActionResult<List<CourseDto>>> GetMyCourses()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var courses = await _courseService.GetEnrolledCoursesAsync(currentUserId);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving your courses." });
            }
        }

        [HttpGet("trainer/{trainerId}")]
        public async Task<ActionResult<List<CourseDto>>> GetCoursesByTrainer(int trainerId)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Only admin can view all trainer courses, trainers can view their own courses
                if (currentUserRole != "Admin" && currentUserId != trainerId)
                {
                    return Forbid();
                }

                var courses = await _courseService.GetCoursesByTrainerAsync(trainerId);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving courses." });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<CourseDto>> CreateCourse([FromBody] CreateCourseDto createCourseDto)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var course = await _courseService.CreateCourseAsync(createCourseDto, currentUserId);
                return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the course." });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<CourseDto>> UpdateCourse(int id, [FromBody] UpdateCourseDto updateCourseDto)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var course = await _courseService.UpdateCourseAsync(id, updateCourseDto, currentUserId);
                return Ok(course);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the course." });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult> DeleteCourse(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var success = await _courseService.DeleteCourseAsync(id, currentUserId);
                
                if (!success)
                {
                    return NotFound(new { message = "Course not found or access denied." });
                }

                return Ok(new { message = "Course deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the course." });
            }
        }

        [HttpPost("{id}/enroll")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult> EnrollInCourse(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var success = await _courseService.EnrollInCourseAsync(currentUserId, id);
                
                if (!success)
                {
                    return BadRequest(new { message = "Unable to enroll in course. You may already be enrolled." });
                }

                return Ok(new { message = "Successfully enrolled in course." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while enrolling in the course." });
            }
        }

        [HttpDelete("{id}/enroll")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult> UnenrollFromCourse(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var success = await _courseService.UnenrollFromCourseAsync(currentUserId, id);
                
                if (!success)
                {
                    return BadRequest(new { message = "Unable to unenroll from course." });
                }

                return Ok(new { message = "Successfully unenrolled from course." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while unenrolling from the course." });
            }
        }

        [HttpGet("{id}/modules")]
        public async Task<ActionResult<List<CourseModuleDto>>> GetCourseModules(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var modules = await _courseService.GetCourseModulesAsync(id, currentUserId);
                return Ok(modules);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving course modules." });
            }
        }

        [HttpPost("{id}/modules")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<CourseModuleDto>> CreateCourseModule(int id, [FromBody] CreateCourseModuleDto createModuleDto)
        {
            try
            {
                var module = await _courseService.CreateCourseModuleAsync(createModuleDto, id);
                return CreatedAtAction(nameof(GetCourseModules), new { id }, module);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the module." });
            }
        }

        [HttpPut("modules/{moduleId}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<CourseModuleDto>> UpdateCourseModule(int moduleId, [FromBody] CreateCourseModuleDto updateModuleDto)
        {
            try
            {
                var module = await _courseService.UpdateCourseModuleAsync(moduleId, updateModuleDto);
                return Ok(module);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the module." });
            }
        }

        [HttpDelete("modules/{moduleId}")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult> DeleteCourseModule(int moduleId)
        {
            try
            {
                var success = await _courseService.DeleteCourseModuleAsync(moduleId);
                
                if (!success)
                {
                    return NotFound(new { message = "Module not found." });
                }

                return Ok(new { message = "Module deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the module." });
            }
        }

        [HttpPost("modules/{moduleId}/progress")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult> UpdateModuleProgress(int moduleId, [FromBody] ModuleProgressDto progressDto)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var success = await _courseService.UpdateModuleProgressAsync(currentUserId, moduleId, progressDto.IsCompleted, progressDto.TimeSpent);
                
                if (!success)
                {
                    return BadRequest(new { message = "Unable to update module progress." });
                }

                return Ok(new { message = "Module progress updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating module progress." });
            }
        }

        [HttpGet("{id}/enrollments")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<List<CourseEnrollmentDto>>> GetCourseEnrollments(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Only admin can view all enrollments, trainers can view their own course enrollments
                if (currentUserRole == "Trainer")
                {
                    // Verify that the trainer owns this course
                    var course = await _courseService.GetCourseByIdAsync(id, currentUserId);
                    if (course == null || course.TrainerId != currentUserId)
                    {
                        return Forbid();
                    }
                }

                var enrollments = await _courseService.GetCourseEnrollmentsAsync(id);
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving course enrollments." });
            }
        }
    }

    public class ModuleProgressDto
    {
        public bool IsCompleted { get; set; }
        public int TimeSpent { get; set; }
    }
}
