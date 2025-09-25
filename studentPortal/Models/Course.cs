namespace studentPortal.Models
{
    public class Course
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string CourseDescription { get; set; } = string.Empty;
        public int CourseDuration { get; set; } // Duration in weeks
        public int CreditHours { get; set; }
        public string Level { get; set; } = string.Empty; // Beginner, Intermediate, Advanced
    }
}
