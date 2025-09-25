using System.ComponentModel.DataAnnotations;

namespace studentPortal.DTOs
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(200, ErrorMessage = "Course name cannot exceed 200 characters")]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course code is required")]
        [StringLength(20, ErrorMessage = "Course code cannot exceed 20 characters")]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course description is required")]
        [StringLength(1000, ErrorMessage = "Course description cannot exceed 1000 characters")]
        public string CourseDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course duration is required")]
        [Range(1, 52, ErrorMessage = "Course duration must be between 1 and 52 weeks")]
        public int CourseDuration { get; set; }

        [Required(ErrorMessage = "Credit hours is required")]
        [Range(1, 10, ErrorMessage = "Credit hours must be between 1 and 10")]
        public int CreditHours { get; set; }

        [Required(ErrorMessage = "Level is required")]
        [RegularExpression("^(Beginner|Intermediate|Advanced)$", ErrorMessage = "Level must be Beginner, Intermediate, or Advanced")]
        public string Level { get; set; } = string.Empty;
    }
}
