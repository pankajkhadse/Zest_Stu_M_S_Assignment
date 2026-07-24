using Authentication.Entities;

namespace Authentication.Model
{
    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? UserName { get; set; }
        public string? Token { get; set; } // ✅ Added - was missing!
        public User.ERole Role { get; set; } // ✅ Will always be Admin
        public DateTime ExpiresAt { get; set; } // ✅ Added - token expiry
        public DateTime? LastLoginAt { get; set; } // ✅ Added - last login time
    }
}