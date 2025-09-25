namespace studentPortal.DTOs
{
    public class GetCourseDto
    {
        public Guid Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string CourseDescription { get; set; } = string.Empty;
        public int CourseDuration { get; set; }
        public int CreditHours { get; set; }
        public string Level { get; set; } = string.Empty;
    }
}
