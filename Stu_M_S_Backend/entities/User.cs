//namespace Authentication.entities

using System.Text.Json.Serialization;

namespace Authentication.Entities
{
    public class User
    {
        public enum ERole
        {
           

            [JsonPropertyName("Admin")]
            Admin = 1
        }

        public Guid Id { get; set; }
        public required string UserName { get; set; }
        public string HashPassword { get; set; }
        public ERole Role { get; set; } = ERole.Admin;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

        // ============================================
        // SOFT DELETE PROPERTIES
        // ============================================
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}