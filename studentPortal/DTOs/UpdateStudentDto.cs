using System.ComponentModel.DataAnnotations;

namespace studentPortal.DTOs
{
    public class UpdateStudentDto
    {
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters")]
        public string Gender { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Nationality cannot exceed 50 characters")]
        public string Nationality { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string Address { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone Number cannot exceed 20 characters")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Parent/Guardian Name cannot exceed 100 characters")]
        public string ParentGuardianName { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Parent/Guardian Contact Number cannot exceed 20 characters")]
        public string ParentGuardianContactNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Grade/Class Applying For cannot exceed 50 characters")]
        public string GradeClassApplyingFor { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        public string Department { get; set; } = string.Empty;

        // Legacy Name property for backward compatibility
        public string Name 
        { 
            get => FullName; 
            set => FullName = value; 
        }
    }
}