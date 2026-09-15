using StudentApi.Data;
using StudentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentApi.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentDbContext _context;

        public StudentRepository(StudentDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
        }

        public async Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Student student)
        {
            _context.Students.Remove(student);
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Students.AnyAsync(s => s.Id == id);
        }

        public async Task SaveChangeAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Student>> SearchAsync(string name)
        {
            return await _context.Students.Where(s => s.Name.Contains(name)).ToListAsync();
        }

        public async Task<List<Student>> FilterByScoreAsync(double score)
        {
            return await _context.Students.Where(s => s.Score >= score).ToListAsync();
        }

        public async Task<List<Student>> SortByScoreAsync()
        {
            return await _context.Students.OrderByDescending(s => s.Score).ToListAsync();
        }

        public async Task<List<Student>> GetPagedAsync(int page, int pageSize)
        {
            return await _context.Students
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.Students.CountAsync();
        }
    }
}

