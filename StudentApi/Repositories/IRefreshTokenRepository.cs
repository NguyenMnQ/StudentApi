using StudentApi.Models;

namespace StudentApi.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken);

        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);

        Task SaveChangeAsync();

        Task<List<RefreshToken>> GetByTokenFamilyIdAsync(Guid tokenFamilyId);

        Task<bool> RotateAsync(RefreshToken oldToken, RefreshToken newToken);

        Task<bool> TryRevokeAsync(int tokenId);

        Task<int> RevokeFamilyAsync(Guid tokenFamilyId);
    }
}
