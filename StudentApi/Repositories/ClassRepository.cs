using Microsoft.EntityFrameworkCore;
using StudentApi.Data;

namespace StudentApi.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly StudentDbContext _context;

        public ClassRepository(StudentDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Classes
                .AnyAsync(c => c.Id == id);
        }
    }
}
