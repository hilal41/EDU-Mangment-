using System.ComponentModel.DataAnnotations;

namespace studentPortal.DTOs
{
    public class UpdateTeacherDto
    {
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        [StringLength(20, ErrorMessage = "Gender cannot exceed 20 characters")]
        public string Gender { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string Address { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone Number cannot exceed 20 characters")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Qualifications cannot exceed 500 characters")]
        public string Qualifications { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Subjects Specialization cannot exceed 200 characters")]
        public string SubjectsSpecialization { get; set; } = string.Empty;

        [Range(0, 50, ErrorMessage = "Years of Experience must be between 0 and 50")]
        public int? YearsOfExperience { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Salary must be a positive number")]
        public int? Salary { get; set; }

        public DateTime? EmploymentStartDate { get; set; }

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