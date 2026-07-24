using Authentication.Entities;

namespace Authentication.Model
{
    public class RegisterResponseDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? UserName { get; set; }
        public User.ERole Role { get; set; } // ✅ Will always be Admin
        public string? Email { get; set; } // ✅ Added
        public DateTime CreatedAt { get; set; } // ✅ Added
    }
}