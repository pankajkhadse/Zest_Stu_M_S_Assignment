using Authentication.Entities;
using Authentication.Model;
using Authentication.Models.Request;

namespace Authentication.Services
{
    public interface IAuthService
    {
        Task<RegisterResponseDTO> RegisterAsync(RegisterDTO request);
        Task<LoginResponseDTO> LoginAsync(UserLoginRequestDTO request);
        Task<bool> UserExistsAsync(string userName);
        Task<User> GetUserByIdAsync(Guid userId);
    }
}