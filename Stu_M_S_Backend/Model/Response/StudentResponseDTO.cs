namespace Authentication.Models.Response
{
    public class StudentResponseDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Course { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        // ✅ CreatedBy stores the Admin ID
        public string? CreatedBy { get; set; }

        // ✅ Added to show the Admin's username (for display purposes)
        public string? CreatedByUserName { get; set; }

        // ✅ UpdatedBy stores the Admin ID who last updated
        public string? UpdatedBy { get; set; }

        
    }
}