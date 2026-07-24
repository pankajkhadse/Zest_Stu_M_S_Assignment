using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Authentication.Entities;

namespace Authentication.Models.Request
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Username is required")]
        [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
        [MaxLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$",
            ErrorMessage = "Password must contain at least one uppercase, one lowercase, one number, and one special character")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // ❌ REMOVE Role field - all users are Admin
        // [JsonConverter(typeof(JsonStringEnumConverter))]
        // public User.ERole Role { get; set; } = User.ERole.Admin;

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
    }
}