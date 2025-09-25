using Microsoft.EntityFrameworkCore;
using studentPortal.Data;
using studentPortal.Models;

namespace studentPortal.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _context;

        public TeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Teacher>> GetAllAsync()
        {
            return await _context.Teachers
                .OrderBy(t => t.FullName)
                .ToListAsync();
        }

        public async Task<Teacher?> GetByIdAsync(Guid id)
        {
            return await _context.Teachers
                .FirstOrDefaultAsync(t => t.Id == id);
        }


        public async Task<Teacher> CreateAsync(Teacher teacher)
        {
            // Generate unique teacher ID if not provided
            if (string.IsNullOrEmpty(teacher.TeacherId))
            {
                teacher.TeacherId = GenerateTeacherId();
            }
            
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task<Teacher> UpdateAsync(Teacher teacher)
        {
            _context.Teachers.Update(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return false;

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return true;
        }

        private string GenerateTeacherId()
        {
            var now = DateTime.Now;
            var dateString = now.ToString("yyyyMMdd");
            var timeString = now.ToString("HHmmss");
            return $"TEA{dateString}{timeString}";
        }
    }
}
