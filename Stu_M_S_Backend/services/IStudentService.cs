using Authentication.Entities;
using Authentication.Model;
using Authentication.Models.Request;
using Authentication.Models.Response;

namespace Authentication.Services
{
    public interface IStudentService
    {
        Task<ApiResponse<StudentResponseDTO>> GetStudentByIdAsync(Guid id);
        Task<ApiResponse<List<StudentResponseDTO>>> GetAllStudentsAsync(bool includeDeleted = false);
        Task<ApiResponse<StudentResponseDTO>> CreateStudentAsync(CreateStudentDTO request, string userId);
        Task<ApiResponse<StudentResponseDTO>> UpdateStudentAsync(Guid id, UpdateStudentDTO request, string userId, string userRole);
        Task<ApiResponse<bool>> DeleteStudentAsync(Guid id, string userId, string userRole);
        Task<ApiResponse<bool>> SoftDeleteStudentAsync(Guid id, string userId, string userRole);
        Task<ApiResponse<bool>> RestoreStudentAsync(Guid id, string userId, string userRole);
        Task<ApiResponse<List<StudentResponseDTO>>> GetStudentsByCourseAsync(string course);
        Task<ApiResponse<List<StudentResponseDTO>>> GetStudentsByAgeRangeAsync(int minAge, int maxAge);
    }
}