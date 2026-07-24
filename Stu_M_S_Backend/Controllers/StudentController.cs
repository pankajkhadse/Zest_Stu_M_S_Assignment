using Authentication.Data;
using Authentication.Models.Request;
using Authentication.Models.Response;
using Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // ✅ Only Admin can access all endpoints
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly MyDbContext _dbContext;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            IStudentService studentService,
            MyDbContext dbContext,
            ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _dbContext = dbContext;
            _logger = logger;
        }

        // ✅ All endpoints now only require Admin role
        // Remove [Authorize(Roles = "Admin,Owner,User")] from individual endpoints
        // The class-level [Authorize(Roles = "Admin")] handles everything

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<StudentResponseDTO>>>> GetAllStudents(
            [FromQuery] bool includeDeleted = false)
        {
            var result = await _studentService.GetAllStudentsAsync(includeDeleted);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<ApiResponse<StudentResponseDTO>>> GetStudent(Guid id)
        {
            var result = await _studentService.GetStudentByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<StudentResponseDTO>>> CreateStudent(CreateStudentDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<StudentResponseDTO>.ErrorResponse("Invalid request data", 400));
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _studentService.CreateStudentAsync(request, userId);

            if (result.Success)
            {
                return CreatedAtAction(nameof(GetStudent), new { id = result.Data?.Id }, result);
            }

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id:Guid}")]
        public async Task<ActionResult<ApiResponse<StudentResponseDTO>>> UpdateStudent(
            Guid id, UpdateStudentDTO request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _studentService.UpdateStudentAsync(id, request, userId, userRole);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("soft-delete/{id:Guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> SoftDeleteStudent(Guid id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _studentService.SoftDeleteStudentAsync(id, userId, userRole);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("permanent-delete/{id:Guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> PermanentDeleteStudent(Guid id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _studentService.DeleteStudentAsync(id, userId, userRole);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("restore/{id:Guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> RestoreStudent(Guid id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _studentService.RestoreStudentAsync(id, userId, userRole);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("course/{course}")]
        public async Task<ActionResult<ApiResponse<List<StudentResponseDTO>>>> GetStudentsByCourse(string course)
        {
            var result = await _studentService.GetStudentsByCourseAsync(course);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("age-range")]
        public async Task<ActionResult<ApiResponse<List<StudentResponseDTO>>>> GetStudentsByAgeRange(
            [FromQuery] int minAge, [FromQuery] int maxAge)
        {
            if (minAge < 1 || maxAge > 120 || minAge > maxAge)
            {
                return BadRequest(ApiResponse<List<StudentResponseDTO>>.ErrorResponse(
                    "Invalid age range. Min age must be >= 1, Max age must be <= 120, and Min age must be less than Max age", 400));
            }

            var result = await _studentService.GetStudentsByAgeRangeAsync(minAge, maxAge);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var totalStudents = await _dbContext.Students.CountAsync(s => !s.IsDeleted);
                var activeStudents = await _dbContext.Students.CountAsync(s => s.IsActive && !s.IsDeleted);
                var deletedStudents = await _dbContext.Students.CountAsync(s => s.IsDeleted);

                var courseStats = await _dbContext.Students
                    .Where(s => !s.IsDeleted)
                    .GroupBy(s => s.Course)
                    .Select(g => new { Course = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    statusCode = 200,
                    data = new
                    {
                        totalStudents,
                        activeStudents,
                        deletedStudents,
                        courseDistribution = courseStats,
                        averageAge = totalStudents > 0 ?
                            await _dbContext.Students.Where(s => !s.IsDeleted).AverageAsync(s => s.Age) : 0
                    },
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting student statistics");
                return StatusCode(500, new
                {
                    success = false,
                    statusCode = 500,
                    message = "Error retrieving statistics",
                    error = ex.Message,
                    timestamp = DateTime.UtcNow
                });
            }
        }
    }
}