namespace StudentApi.Repositories
{
    public interface IClassRepository
    {
        Task<bool> ExistsAsync(int id);
    }
}
