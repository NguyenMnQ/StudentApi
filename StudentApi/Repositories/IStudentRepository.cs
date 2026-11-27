using StudentApi.DTO_DataTransferObject;
using StudentApi.Models;

namespace StudentApi.Repositories
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(int id);

        Task AddAsync(Student student);

        Task UpdateAsync(Student student);

        Task DeleteAsync(Student student);

        Task<bool> ExistsAsync(int id);
        Task SaveChangeAsync();
        Task<List<Student>> SearchAsync(string name);
        Task<List<Student>> FilterByScoreAsync(double score);
        Task<List<Student>> SortByScoreAsync();
        Task<List<Student>> GetPagedAsync(int page, int pageSize);
        Task<int> CountAsync();
        Task<Student?> GetByIdForUpdateAsync(int id);
        Task<StudentResponseDto?> GetResponseByIdAsync(int id);
        Task<List<Student>> GetPagedByScoreAsync(double minScore,int page, int pageSize);
        Task<int> CountByScoreAsync(double minScore);
    }
}
