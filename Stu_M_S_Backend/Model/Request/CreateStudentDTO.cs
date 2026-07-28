using System.ComponentModel.DataAnnotations;

namespace Authentication.Models.Request
{
    public class CreateStudentDTO
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Course is required")]
        [MaxLength(100, ErrorMessage = "Course cannot exceed 100 characters")]
        public string Course { get; set; } = string.Empty;

        //// ✅ Keep as string for input, will be converted to Guid
        //public string? UserId { get; set; }
    }
}