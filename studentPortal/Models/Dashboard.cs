namespace studentPortal.Models
{
    public class DashboardStats
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalCourses { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    public class DashboardSummary
    {
        public DashboardStats Stats { get; set; } = new DashboardStats();
        public List<RecentActivity> RecentActivities { get; set; } = new List<RecentActivity>();
        public CoursesByLevel CourseDistribution { get; set; } = new CoursesByLevel();
        public StudentsByDepartment StudentDistribution { get; set; } = new StudentsByDepartment();
    }

    public class RecentActivity
    {
        public string Type { get; set; } = string.Empty; // Student, Teacher, Course
        public string Action { get; set; } = string.Empty; // Created, Updated, Deleted
        public string Name { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class CoursesByLevel
    {
        public int BeginnerCourses { get; set; }
        public int IntermediateCourses { get; set; }
        public int AdvancedCourses { get; set; }
    }

    public class StudentsByDepartment
    {
        public Dictionary<string, int> Departments { get; set; } = new Dictionary<string, int>();
    }
}
