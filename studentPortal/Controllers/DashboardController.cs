using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using studentPortal.Data;
using studentPortal.Models;

namespace studentPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get complete dashboard data - all statistics, charts, and recent activities
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<DashboardSummary>> GetDashboard()
        {
            try
            {
                var summary = new DashboardSummary
                {
                    Stats = new DashboardStats
                    {
                        TotalStudents = await _context.Students.CountAsync(),
                        TotalTeachers = await _context.Teachers.CountAsync(),
                        TotalCourses = await _context.Courses.CountAsync(),
                        LastUpdated = DateTime.Now
                    },
                    CourseDistribution = await GetCoursesByLevelAsync(),
                    StudentDistribution = await GetStudentsByDepartmentAsync(),
                    RecentActivities = await GetRecentActivitiesAsync()
                };
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching dashboard data", error = ex.Message });
            }
        }

        /// <summary>
        /// Get system health check
        /// </summary>
        [HttpGet("health")]
        public ActionResult GetHealthCheck()
        {
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.Now,
                version = "1.0.0",
                environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"
            });
        }

        private async Task<CoursesByLevel> GetCoursesByLevelAsync()
        {
            var coursesByLevel = await _context.Courses
                .GroupBy(c => c.Level)
                .Select(g => new { Level = g.Key, Count = g.Count() })
                .ToListAsync();

            var distribution = new CoursesByLevel();

            foreach (var item in coursesByLevel)
            {
                switch (item.Level.ToLower())
                {
                    case "beginner":
                        distribution.BeginnerCourses = item.Count;
                        break;
                    case "intermediate":
                        distribution.IntermediateCourses = item.Count;
                        break;
                    case "advanced":
                        distribution.AdvancedCourses = item.Count;
                        break;
                }
            }

            return distribution;
        }

        private async Task<StudentsByDepartment> GetStudentsByDepartmentAsync()
        {
            var studentsByDept = await _context.Students
                .Where(s => !string.IsNullOrEmpty(s.Department))
                .GroupBy(s => s.Department)
                .Select(g => new { Department = g.Key, Count = g.Count() })
                .ToListAsync();

            var distribution = new StudentsByDepartment();
            
            foreach (var item in studentsByDept)
            {
                distribution.Departments[item.Department] = item.Count;
            }

            return distribution;
        }

        private async Task<List<RecentActivity>> GetRecentActivitiesAsync()
        {
            var activities = new List<RecentActivity>();

            // Get recent students (last 3)
            var recentStudents = await _context.Students
                .OrderByDescending(s => s.CarteDate)
                .Take(3)
                .Select(s => new RecentActivity
                {
                    Type = "Student",
                    Action = "Created",
                    Name = s.FullName,
                    Timestamp = s.CarteDate
                })
                .ToListAsync();

            // Get recent teachers (last 2)
            var recentTeachers = await _context.Teachers
                .OrderByDescending(t => t.CarteDate)
                .Take(2)
                .Select(t => new RecentActivity
                {
                    Type = "Teacher",
                    Action = "Created",
                    Name = t.FullName,
                    Timestamp = t.CarteDate
                })
                .ToListAsync();

            activities.AddRange(recentStudents);
            activities.AddRange(recentTeachers);

            // Sort by timestamp descending and take top 5
            return activities.OrderByDescending(a => a.Timestamp).Take(5).ToList();
        }
    }
}
