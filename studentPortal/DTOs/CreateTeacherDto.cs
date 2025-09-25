using System.ComponentModel.DataAnnotations;

namespace studentPortal.DTOs
{
    public class CreateTeacherDto
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters")]
        public string Gender { get; set; } = string.Empty;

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

        [Required(ErrorMessage = "Qualifications are required")]
        [StringLength(500, ErrorMessage = "Qualifications cannot exceed 500 characters")]
        public string Qualifications { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subjects Specialization is required")]
        [StringLength(200, ErrorMessage = "Subjects Specialization cannot exceed 200 characters")]
        public string SubjectsSpecialization { get; set; } = string.Empty;

        [Required(ErrorMessage = "Years of Experience is required")]
        [Range(0, 50, ErrorMessage = "Years of Experience must be between 0 and 50")]
        public int YearsOfExperience { get; set; }

        [Required(ErrorMessage = "Salary is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Salary must be a positive number")]
        public int Salary { get; set; } = 0;

        [Required(ErrorMessage = "Employment Start Date is required")]
        public DateTime EmploymentStartDate { get; set; }

        // Optional Subject for backward compatibility
        [StringLength(100, ErrorMessage = "Subject cannot exceed 100 characters")]
        public string Subject { get; set; } = string.Empty;

        // Legacy Name property for backward compatibility
        public string Name 
        { 
            get => FullName; 
            set => FullName = value; 
        }
    }
}