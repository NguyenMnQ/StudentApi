using StudentApi.DTO_DataTransferObject;

namespace StudentApi.Services
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginDto dto);
    }
}
