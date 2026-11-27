using StudentApi.DTO_DataTransferObject;

namespace StudentApi.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);

        Task<LoginResponseDto?> RefreshAsync(RefreshRequestDto dto);

        Task<bool> LogoutAsync(LogoutRequestDto dto);
    }
}
