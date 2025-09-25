using System.ComponentModel.DataAnnotations;

namespace studentPortal.DTOs
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nationality is required")]
        [StringLength(50, ErrorMessage = "Nationality cannot exceed 50 characters")]
        public string Nationality { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required")]
        [StringLength(20, ErrorMessage = "Phone Number cannot exceed 20 characters")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parent/Guardian Name is required")]
        [StringLength(100, ErrorMessage = "Parent/Guardian Name cannot exceed 100 characters")]
        public string ParentGuardianName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parent/Guardian Contact Number is required")]
        [StringLength(20, ErrorMessage = "Parent/Guardian Contact Number cannot exceed 20 characters")]
        public string ParentGuardianContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Grade/Class Applying For is required")]
        [StringLength(50, ErrorMessage = "Grade/Class Applying For cannot exceed 50 characters")]
        public string GradeClassApplyingFor { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        public string Department { get; set; } = string.Empty;
    }
}
