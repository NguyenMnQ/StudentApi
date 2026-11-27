using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTO_DataTransferObject;
using StudentApi.Models;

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
            return await _context.Students.AsNoTracking().Include(s => s.Class).ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.AsNoTracking().Include(s => s.Class).FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<StudentResponseDto?> GetResponseByIdAsync(int id)
        {
            return await _context.Students
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new StudentResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Score = s.Score,
                    ClassId = s.ClassId,
                    ClassName = s.Class != null
                        ? s.Class.ClassName
                        : "Chưa phân lớp"
                })
                .FirstOrDefaultAsync();
        }
        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
        }

        public Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            return Task.CompletedTask;
        }
        public async Task<Student?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Class)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public Task DeleteAsync(Student student)
        {
            _context.Students.Remove(student);
            return Task.CompletedTask;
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
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

            return await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.Students.CountAsync();
        }

        public async Task<List<Student>> GetPagedByScoreAsync(double minScore, int page, int pageSize)
        {
            if (minScore < 0)
                throw new ArgumentOutOfRangeException(nameof(minScore));

            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

            return await _context.Students
                .AsNoTracking()
                .Where(s => s.Score >= minScore)
                .OrderBy(s => s.Score)
                .ThenBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<int> CountByScoreAsync(double minScore)
        {
            return await _context.Students
                .CountAsync(s => s.Score >= minScore);
        }
    }
}

