//using Authentication.Data;
//using Authentication.Entities;
//using Authentication.Models.Request;
//using Authentication.Models.Response;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;

//namespace Authentication.Services
//{
//    public class StudentService : IStudentService
//    {
//        private readonly MyDbContext _dbContext;
//        private readonly ILogger<StudentService> _logger;

//        public StudentService(MyDbContext dbContext, ILogger<StudentService> logger)
//        {
//            _dbContext = dbContext;
//            _logger = logger;
//        }

//        public async Task<ApiResponse<StudentResponseDTO>> GetStudentByIdAsync(Guid id)
//        {
//            try
//            {
//                var student = await _dbContext.Students
//                    .Where(s => s.Id == id && !s.IsDeleted)
//                    .Select(s => new StudentResponseDTO
//                    {
//                        Id = s.Id,
//                        Name = s.Name,
//                        Email = s.Email,
//                        Age = s.Age,
//                        Course = s.Course,
//                        CreatedDate = s.CreatedDate,
//                        UpdatedDate = s.UpdatedDate,
//                        IsActive = s.IsActive,
//                        IsDeleted = s.IsDeleted,
//                        CreatedBy = s.CreatedBy,
//                        CreatedByUserName = _dbContext.Users
//                            .Where(u => u.Id.ToString() == s.CreatedBy)
//                            .Select(u => u.UserName)
//                            .FirstOrDefault() // Get the admin's username
//                    })
//                    .FirstOrDefaultAsync();

//                if (student == null)
//                {
//                    return ApiResponse<StudentResponseDTO>.ErrorResponse("Student not found", 404);
//                }

//                return ApiResponse<StudentResponseDTO>.SuccessResponse(student);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error getting student {id}");
//                return ApiResponse<StudentResponseDTO>.ErrorResponse("Error retrieving student", 500);
//            }
//        }

//        public async Task<ApiResponse<List<StudentResponseDTO>>> GetAllStudentsAsync(bool includeDeleted = false)
//        {
//            try
//            {
//                var query = _dbContext.Students.AsQueryable();

//                if (!includeDeleted)
//                {
//                    query = query.Where(s => !s.IsDeleted);
//                }

//                var students = await query
//                    .Select(s => new StudentResponseDTO
//                    {
//                        Id = s.Id,
//                        Name = s.Name,
//                        Email = s.Email,
//                        Age = s.Age,
//                        Course = s.Course,
//                        CreatedDate = s.CreatedDate,
//                        UpdatedDate = s.UpdatedDate,
//                        IsActive = s.IsActive,
//                        IsDeleted = s.IsDeleted,
//                        CreatedBy = s.CreatedBy,
//                        CreatedByUserName = _dbContext.Users
//                            .Where(u => u.Id.ToString() == s.CreatedBy)
//                            .Select(u => u.UserName)
//                            .FirstOrDefault()
//                    })
//                    .OrderBy(s => s.Name)
//                    .ToListAsync();

//                return ApiResponse<List<StudentResponseDTO>>.SuccessResponse(students);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error getting all students");
//                return ApiResponse<List<StudentResponseDTO>>.ErrorResponse("Error retrieving students", 500);
//            }
//        }

//        public async Task<ApiResponse<StudentResponseDTO>> CreateStudentAsync(CreateStudentDTO request, string userId)
//        {
//            try
//            {
//                // Check if student with same email exists
//                var existingStudent = await _dbContext.Students
//                    .FirstOrDefaultAsync(s => s.Email == request.Email && !s.IsDeleted);

//                if (existingStudent != null)
//                {
//                    return ApiResponse<StudentResponseDTO>.ErrorResponse("A student with this email already exists", 400);
//                }

//                var student = new Student
//                {
//                    Id = Guid.NewGuid(),
//                    Name = request.Name,
//                    Email = request.Email,
//                    Age = request.Age,
//                    Course = request.Course,
//                    CreatedDate = DateTime.UtcNow,
//                    CreatedBy = userId, // ✅ Store the Admin's ID who created this
//                    IsActive = true,
//                    IsDeleted = false
//                };

//                _dbContext.Students.Add(student);
//                await _dbContext.SaveChangesAsync();

//                // Get the admin's username for response
//                var adminUser = await _dbContext.Users
//                    .FirstOrDefaultAsync(u => u.Id.ToString() == userId);

//                _logger.LogInformation($"Student {student.Name} created by Admin: {adminUser?.UserName} (ID: {userId})");

//                var response = new StudentResponseDTO
//                {
//                    Id = student.Id,
//                    Name = student.Name,
//                    Email = student.Email,
//                    Age = student.Age,
//                    Course = student.Course,
//                    CreatedDate = student.CreatedDate,
//                    IsActive = student.IsActive,
//                    IsDeleted = student.IsDeleted,
//                    CreatedBy = student.CreatedBy,
//                    CreatedByUserName = adminUser?.UserName // ✅ Show admin name
//                };

//                return ApiResponse<StudentResponseDTO>.SuccessResponse(response, "Student created successfully");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error creating student");
//                return ApiResponse<StudentResponseDTO>.ErrorResponse("Error creating student", 500);
//            }
//        }

//        public async Task<ApiResponse<StudentResponseDTO>> UpdateStudentAsync(Guid id, UpdateStudentDTO request, string userId, string userRole)
//        {
//            try
//            {
//                var student = await _dbContext.Students
//                    .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

//                if (student == null)
//                {
//                    return ApiResponse<StudentResponseDTO>.ErrorResponse("Student not found", 404);
//                }

//                // Only Admin can update
//                if (userRole != "Admin")
//                {
//                    return ApiResponse<StudentResponseDTO>.ErrorResponse("Only Admin can update students", 403);
//                }

//                // ============================================
//                // ✅ UPDATE ONLY FIELDS THAT ARE PROVIDED
//                // ============================================

//                // Update Name - only if provided
//                if (!string.IsNullOrEmpty(request.Name))
//                {
//                    student.Name = request.Name;
//                }

//                // Update Email - only if provided AND different from current
//                if (!string.IsNullOrEmpty(request.Email) && request.Email != student.Email)
//                {
//                    // Check if email is taken by another student
//                    var existingStudent = await _dbContext.Students
//                        .FirstOrDefaultAsync(s => s.Email == request.Email && s.Id != id && !s.IsDeleted);

//                    if (existingStudent != null)
//                    {
//                        return ApiResponse<StudentResponseDTO>.ErrorResponse("Email is already in use by another student", 400);
//                    }
//                    student.Email = request.Email;
//                }

//                // Update Age - only if provided
//                if (request.Age.HasValue)
//                {
//                    student.Age = request.Age.Value;
//                }

//                // Update Course - only if provided
//                if (!string.IsNullOrEmpty(request.Course))
//                {
//                    student.Course = request.Course;
//                }

//                // Update IsActive - only if provided
//                if (request.IsActive.HasValue)
//                {
//                    student.IsActive = request.IsActive.Value;
//                }

//                // Always update these timestamps
//                student.UpdatedDate = DateTime.UtcNow;
//                student.UpdatedBy = userId;

//                await _dbContext.SaveChangesAsync();

//                // Get the admin's username for response
//                var adminUser = await _dbContext.Users
//                    .FirstOrDefaultAsync(u => u.Id.ToString() == userId);

//                _logger.LogInformation($"Student {student.Name} (ID: {id}) updated by Admin: {adminUser?.UserName}");

//                var response = new StudentResponseDTO
//                {
//                    Id = student.Id,
//                    Name = student.Name,
//                    Email = student.Email,
//                    Age = student.Age,
//                    Course = student.Course,
//                    CreatedDate = student.CreatedDate,
//                    UpdatedDate = student.UpdatedDate,
//                    IsActive = student.IsActive,
//                    IsDeleted = student.IsDeleted,
//                    CreatedBy = student.CreatedBy,
//                    CreatedByUserName = adminUser?.UserName,
//                    UpdatedBy = student.UpdatedBy
//                };

//                return ApiResponse<StudentResponseDTO>.SuccessResponse(response, "Student updated successfully");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error updating student {id}");
//                return ApiResponse<StudentResponseDTO>.ErrorResponse("Error updating student", 500);
//            }
//        }

//        // Other methods remain the same but without UserId references...
//        // DeleteStudentAsync, SoftDeleteStudentAsync, RestoreStudentAsync, etc.
//        // Just remove any UserId references from them

//        public async Task<ApiResponse<bool>> DeleteStudentAsync(Guid id, string userId, string userRole)
//        {
//            try
//            {
//                var student = await _dbContext.Students
//                    .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

//                if (student == null)
//                {
//                    return ApiResponse<bool>.ErrorResponse("Student not found", 404);
//                }

//                if (userRole != "Admin")
//                {
//                    return ApiResponse<bool>.ErrorResponse("Only Admin can permanently delete students", 403);
//                }

//                _dbContext.Students.Remove(student);
//                await _dbContext.SaveChangesAsync();

//                _logger.LogWarning($"Student {student.Name} (ID: {id}) permanently deleted by Admin: {userId}");

//                return ApiResponse<bool>.SuccessResponse(true, "Student permanently deleted");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error deleting student {id}");
//                return ApiResponse<bool>.ErrorResponse("Error deleting student", 500);
//            }
//        }

//        public async Task<ApiResponse<bool>> SoftDeleteStudentAsync(Guid id, string userId, string userRole)
//        {
//            try
//            {
//                var student = await _dbContext.Students
//                    .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

//                if (student == null)
//                {
//                    return ApiResponse<bool>.ErrorResponse("Student not found or already deleted", 404);
//                }

//                if (userRole != "Admin")
//                {
//                    return ApiResponse<bool>.ErrorResponse("Only Admin can delete students", 403);
//                }

//                student.IsDeleted = true;
//                student.DeletedAt = DateTime.UtcNow;
//                student.DeletedBy = userId;
//                student.IsActive = false;

//                await _dbContext.SaveChangesAsync();

//                _logger.LogInformation($"Student {student.Name} (ID: {id}) soft-deleted by Admin: {userId}");

//                return ApiResponse<bool>.SuccessResponse(true, "Student soft-deleted successfully");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error soft-deleting student {id}");
//                return ApiResponse<bool>.ErrorResponse("Error soft-deleting student", 500);
//            }
//        }

//        public async Task<ApiResponse<bool>> RestoreStudentAsync(Guid id, string userId, string userRole)
//        {
//            try
//            {
//                var student = await _dbContext.Students
//                    .FirstOrDefaultAsync(s => s.Id == id && s.IsDeleted);

//                if (student == null)
//                {
//                    return ApiResponse<bool>.ErrorResponse("Student not found or not deleted", 404);
//                }

//                if (userRole != "Admin")
//                {
//                    return ApiResponse<bool>.ErrorResponse("Only Admin can restore students", 403);
//                }

//                student.IsDeleted = false;
//                student.DeletedAt = null;
//                student.DeletedBy = null;
//                student.IsActive = true;
//                student.UpdatedDate = DateTime.UtcNow;
//                student.UpdatedBy = userId;

//                await _dbContext.SaveChangesAsync();

//                _logger.LogInformation($"Student {student.Name} (ID: {id}) restored by Admin: {userId}");

//                return ApiResponse<bool>.SuccessResponse(true, "Student restored successfully");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error restoring student {id}");
//                return ApiResponse<bool>.ErrorResponse("Error restoring student", 500);
//            }
//        }

//        public async Task<ApiResponse<List<StudentResponseDTO>>> GetStudentsByCourseAsync(string course)
//        {
//            try
//            {
//                var students = await _dbContext.Students
//                    .Where(s => s.Course.ToLower() == course.ToLower() && !s.IsDeleted)
//                    .Select(s => new StudentResponseDTO
//                    {
//                        Id = s.Id,
//                        Name = s.Name,
//                        Email = s.Email,
//                        Age = s.Age,
//                        Course = s.Course,
//                        CreatedDate = s.CreatedDate,
//                        IsActive = s.IsActive,
//                        CreatedBy = s.CreatedBy,
//                        CreatedByUserName = _dbContext.Users
//                            .Where(u => u.Id.ToString() == s.CreatedBy)
//                            .Select(u => u.UserName)
//                            .FirstOrDefault()
//                    })
//                    .OrderBy(s => s.Name)
//                    .ToListAsync();

//                return ApiResponse<List<StudentResponseDTO>>.SuccessResponse(students);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error getting students by course {course}");
//                return ApiResponse<List<StudentResponseDTO>>.ErrorResponse("Error retrieving students", 500);
//            }
//        }

//        public async Task<ApiResponse<List<StudentResponseDTO>>> GetStudentsByAgeRangeAsync(int minAge, int maxAge)
//        {
//            try
//            {
//                var students = await _dbContext.Students
//                    .Where(s => s.Age >= minAge && s.Age <= maxAge && !s.IsDeleted)
//                    .Select(s => new StudentResponseDTO
//                    {
//                        Id = s.Id,
//                        Name = s.Name,
//                        Email = s.Email,
//                        Age = s.Age,
//                        Course = s.Course,
//                        CreatedDate = s.CreatedDate,
//                        IsActive = s.IsActive,
//                        CreatedBy = s.CreatedBy,
//                        CreatedByUserName = _dbContext.Users
//                            .Where(u => u.Id.ToString() == s.CreatedBy)
//                            .Select(u => u.UserName)
//                            .FirstOrDefault()
//                    })
//                    .OrderBy(s => s.Age)
//                    .ThenBy(s => s.Name)
//                    .ToListAsync();

//                return ApiResponse<List<StudentResponseDTO>>.SuccessResponse(students);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Error getting students by age range {minAge}-{maxAge}");
//                return ApiResponse<List<StudentResponseDTO>>.ErrorResponse("Error retrieving students", 500);
//            }
//        }
//    }
//}

using Authentication.Data;
using Authentication.Entities;
using Authentication.Models.Request;
using Authentication.Models.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Authentication.Services
{
    public class StudentService : IStudentService
    {
        private readonly MyDbContext _dbContext;
        private readonly ILogger<StudentService> _logger;

        public StudentService(MyDbContext dbContext, ILogger<StudentService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<ApiResponse<StudentResponseDTO>> GetStudentByIdAsync(Guid id)
        {
            try
            {
                var student = await _dbContext.Students
                    .Where(s => s.Id == id && !s.IsDeleted)
                    .Select(s => new StudentResponseDTO
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Email = s.Email,
                        Age = s.Age,
                        Course = s.Course,
                        CreatedDate = s.CreatedDate,
                        UpdatedDate = s.UpdatedDate,
                        IsActive = s.IsActive,
                        IsDeleted = s.IsDeleted,
                        CreatedBy = s.CreatedBy,
                        CreatedByUserName = _dbContext.Users
                            .Where(u => u.Id.ToString() == s.CreatedBy)
                            .Select(u => u.UserName)
                            .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                if (student == null)
                {
                    return ApiResponse<StudentResponseDTO>.ErrorResponse("Student not found", 404);
                }

                return ApiResponse<StudentResponseDTO>.SuccessResponse(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting student {id}");
                return ApiResponse<StudentResponseDTO>.ErrorResponse("Error retrieving student", 500);
            }
        }

        public async Task<ApiResponse<List<StudentResponseDTO>>> GetAllStudentsAsync(bool includeDeleted = false)
        {
            try
            {
                var query = _dbContext.Students.AsQueryable();

                if (!includeDeleted)
                {
                    query = query.Where(s => !s.IsDeleted);
                }

                var students = await query
                    .Select(s => new StudentResponseDTO
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Email = s.Email,
                        Age = s.Age,
                        Course = s.Course,
                        CreatedDate = s.CreatedDate,
                        UpdatedDate = s.UpdatedDate,
                        IsActive = s.IsActive,
                        IsDeleted = s.IsDeleted,
                        CreatedBy = s.CreatedBy,
                        CreatedByUserName = _dbContext.Users
                            .Where(u => u.Id.ToString() == s.CreatedBy)
                            .Select(u => u.UserName)
                            .FirstOrDefault()
                    })
                    .OrderBy(s => s.Name)
                    .ToListAsync();

                return ApiResponse<List<StudentResponseDTO>>.SuccessResponse(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all students");
                return ApiResponse<List<StudentResponseDTO>>.ErrorResponse("Error retrieving students", 500);
            }
        }

        public async Task<ApiResponse<StudentResponseDTO>> CreateStudentAsync(CreateStudentDTO request, string userId)
        {
            try
            {
                // Check if student with same email exists
                var existingStudent = await _dbContext.Students
                    .FirstOrDefaultAsync(s => s.Email == request.Email && !s.IsDeleted);

                if (existingStudent != null)
                {
                    return ApiResponse<StudentResponseDTO>.ErrorResponse("A student with this email already exists", 400);
                }

                var student = new Student
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Email = request.Email,
                    Age = request.Age,
                    Course = request.Course,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = userId,
                    IsActive = true,
                    IsDeleted = false
                };

                _dbContext.Students.Add(student);
                await _dbContext.SaveChangesAsync();

                // Get the admin's username for response
                var adminUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Id.ToString() == userId);

                _logger.LogInformation($"Student {student.Name} created by Admin: {adminUser?.UserName} (ID: {userId})");

                var response = new StudentResponseDTO
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Age = student.Age,
                    Course = student.Course,
                    CreatedDate = student.CreatedDate,
                    IsActive = student.IsActive,
                    IsDeleted = student.IsDeleted,
                    CreatedBy = student.CreatedBy,
                    CreatedByUserName = adminUser?.UserName
                };

                return ApiResponse<StudentResponseDTO>.SuccessResponse(response, "Student created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student");
                return ApiResponse<StudentResponseDTO>.ErrorResponse("Error creating student", 500);
            }
        }

        // ============================================
        // ✅ UPDATED: Update only provided fields
        // ============================================
        public async Task<ApiResponse<StudentResponseDTO>> UpdateStudentAsync(Guid id, UpdateStudentDTO request, string userId, string userRole)
        {
            try
            {
                var student = await _dbContext.Students
                    .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

                if (student == null)
                {
                    return ApiResponse<StudentResponseDTO>.ErrorResponse("Student not found", 404);
                }

                // Only Admin can update
                if (userRole != "Admin")
                {
                    return ApiResponse<StudentResponseDTO>.ErrorResponse("Only Admin can update students", 403);
                }

                // ============================================
                // ✅ UPDATE ONLY FIELDS THAT ARE PROVIDED
                // ============================================

                // Update Name - only if provided
                if (!string.IsNullOrEmpty(request.Name))
                {
                    student.Name = request.Name;
                }

                // Update Email - only if provided AND different from current
                if (!string.IsNullOrEmpty(request.Email) && request.Email != student.Email)
                {
                    // Check if email is taken by another student
                    var existingStudent = await _dbContext.Students
                        .FirstOrDefaultAsync(s => s.Email == request.Email && s.Id != id && !s.IsDeleted);

                    if (existingStudent != null)
                    {
                        return ApiResponse<StudentResponseDTO>.ErrorResponse("Email is already in use by another student", 400);
                    }
                    student.Email = request.Email;
                }

                // Update Age - only if provided
                if (request.Age.HasValue)
                {
                    student.Age = request.Age.Value;
                }

                // Update Course - only if provided
                if (!string.IsNullOrEmpty(request.Course))
                {
                    student.Course = request.Course;
                }

                // Update IsActive - only if provided
                if (request.IsActive.HasValue)
                {
                    student.IsActive = request.IsActive.Value;
                }

                // Always update these timestamps
                student.UpdatedDate = DateTime.UtcNow;
                student.UpdatedBy = userId;

                await _dbContext.SaveChangesAsync();

                // Get the admin's username for response
                var adminUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Id.ToString() == userId);

                _logger.LogInformation($"Student {student.Name} (ID: {id}) updated by Admin: {adminUser?.UserName}");

                var response = new StudentResponseDTO
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Age = student.Age,
                    Course = student.Course,
                    CreatedDate = student.CreatedDate,
                    UpdatedDate = student.UpdatedDate,
                    IsActive = student.IsActive,
                    IsDeleted = student.IsDeleted,
                    CreatedBy = student.CreatedBy,
                    CreatedByUserName = adminUser?.UserName,
                    UpdatedBy = student.UpdatedBy
                };

                return ApiResponse<StudentResponseDTO>.SuccessResponse(response, "Student updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating student {id}");
                return ApiResponse<StudentResponseDTO>.ErrorResponse("Error updating student", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteStudentAsync(Guid id, string userId, string userRole)
        {
            try
            {
                var student = await _dbContext.Students
                    .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

                if (student == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Student not found", 404);
                }

                if (userRole != "Admin")
                {
                    return ApiResponse<bool>.ErrorResponse("Only Admin can permanently delete students", 403);
                }

                _dbContext.Students.Remove(student);
                await _dbContext.SaveChangesAsync();

                _logger.LogWarning($"Student {student.Name} (ID: {id}) permanently deleted by Admin: {userId}");

                return ApiResponse<bool>.SuccessResponse(true, "Student permanently deleted");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting student {id}");
                return ApiResponse<bool>.ErrorResponse("Error deleting student", 500);
            }
        }

        public async Task<ApiResponse<bool>> SoftDeleteStudentAsync(Guid id, string userId, string userRole)
        {
            try
            {
                var student = await _dbContext.Students
                    .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted);

                if (student == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Student not found or already deleted", 404);
                }

                if (userRole != "Admin")
                {
                    return ApiResponse<bool>.ErrorResponse("Only Admin can delete students", 403);
                }

                student.IsDeleted = true;
                student.DeletedAt = DateTime.UtcNow;
                student.DeletedBy = userId;
                student.IsActive = false;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation($"Student {student.Name} (ID: {id}) soft-deleted by Admin: {userId}");

                return ApiResponse<bool>.SuccessResponse(true, "Student soft-deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error soft-deleting student {id}");
                return ApiResponse<bool>.ErrorResponse("Error soft-deleting student", 500);
            }
        }

        public async Task<ApiResponse<bool>> RestoreStudentAsync(Guid id, string userId, string userRole)
        {
            try
            {
                var student = await _dbContext.Students
                    .FirstOrDefaultAsync(s => s.Id == id && s.IsDeleted);

                if (student == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Student not found or not deleted", 404);
                }

                if (userRole != "Admin")
                {
                    return ApiResponse<bool>.ErrorResponse("Only Admin can restore students", 403);
                }

                student.IsDeleted = false;
                student.DeletedAt = null;
                student.DeletedBy = null;
                student.IsActive = true;
                student.UpdatedDate = DateTime.UtcNow;
                student.UpdatedBy = userId;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation($"Student {student.Name} (ID: {id}) restored by Admin: {userId}");

                return ApiResponse<bool>.SuccessResponse(true, "Student restored successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error restoring student {id}");
                return ApiResponse<bool>.ErrorResponse("Error restoring student", 500);
            }
        }

        public async Task<ApiResponse<List<StudentResponseDTO>>> GetStudentsByCourseAsync(string course)
        {
            try
            {
                var students = await _dbContext.Students
                    .Where(s => s.Course.ToLower() == course.ToLower() && !s.IsDeleted)
                    .Select(s => new StudentResponseDTO
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Email = s.Email,
                        Age = s.Age,
                        Course = s.Course,
                        CreatedDate = s.CreatedDate,
                        IsActive = s.IsActive,
                        CreatedBy = s.CreatedBy,
                        CreatedByUserName = _dbContext.Users
                            .Where(u => u.Id.ToString() == s.CreatedBy)
                            .Select(u => u.UserName)
                            .FirstOrDefault()
                    })
                    .OrderBy(s => s.Name)
                    .ToListAsync();

                return ApiResponse<List<StudentResponseDTO>>.SuccessResponse(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting students by course {course}");
                return ApiResponse<List<StudentResponseDTO>>.ErrorResponse("Error retrieving students", 500);
            }
        }

        public async Task<ApiResponse<List<StudentResponseDTO>>> GetStudentsByAgeRangeAsync(int minAge, int maxAge)
        {
            try
            {
                var students = await _dbContext.Students
                    .Where(s => s.Age >= minAge && s.Age <= maxAge && !s.IsDeleted)
                    .Select(s => new StudentResponseDTO
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Email = s.Email,
                        Age = s.Age,
                        Course = s.Course,
                        CreatedDate = s.CreatedDate,
                        IsActive = s.IsActive,
                        CreatedBy = s.CreatedBy,
                        CreatedByUserName = _dbContext.Users
                            .Where(u => u.Id.ToString() == s.CreatedBy)
                            .Select(u => u.UserName)
                            .FirstOrDefault()
                    })
                    .OrderBy(s => s.Age)
                    .ThenBy(s => s.Name)
                    .ToListAsync();

                return ApiResponse<List<StudentResponseDTO>>.SuccessResponse(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting students by age range {minAge}-{maxAge}");
                return ApiResponse<List<StudentResponseDTO>>.ErrorResponse("Error retrieving students", 500);
            }
        }
    }
}