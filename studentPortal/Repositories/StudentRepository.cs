using Microsoft.EntityFrameworkCore;
using studentPortal.Data;
using studentPortal.Models;

namespace studentPortal.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .OrderBy(s => s.FullName)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(Guid id)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task<Student> CreateAsync(Student student)
        {
            // Generate unique student ID if not provided
            if (string.IsNullOrEmpty(student.StudentId))
            {
                student.StudentId = GenerateStudentId();
            }
            
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

        private string GenerateStudentId()
        {
            var now = DateTime.Now;
            var dateString = now.ToString("yyyyMMdd");
            var timeString = now.ToString("HHmmss");
            return $"STU{dateString}{timeString}";
        }
    }
}
