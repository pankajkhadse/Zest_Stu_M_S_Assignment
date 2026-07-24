using System.ComponentModel.DataAnnotations;

namespace Authentication.Models.Request
{
    public class UpdateStudentDTO
    {
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string? Name { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string? Email { get; set; }

        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int? Age { get; set; }

        [MaxLength(100, ErrorMessage = "Course cannot exceed 100 characters")]
        public string? Course { get; set; }

        public bool? IsActive { get; set; }

        // ✅ Optional: Allow updating UserId
        public string? UserId { get; set; }
    }
}