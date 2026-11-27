using StudentApi.Data;
using StudentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentApi.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly StudentDbContext _context;

        public RefreshTokenRepository(StudentDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
        {
            return await _context.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        }

        public async Task SaveChangeAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<RefreshToken>> GetByTokenFamilyIdAsync(Guid tokenFamilyId)
        {
            return await _context.RefreshTokens
                .Where(rt => rt.TokenFamilyId == tokenFamilyId)
                .ToListAsync();
        }

        public async Task<bool> RotateAsync(RefreshToken oldToken, RefreshToken newToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                bool revoked = await TryRevokeAsync(oldToken.Id);

                if (!revoked)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                await _context.RefreshTokens.AddAsync(newToken);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> TryRevokeAsync(int tokenId)
        {
            int affectedRows = await _context.RefreshTokens
                .Where(rt =>
                    rt.Id == tokenId &&
                    rt.RevokedAt == null &&
                    rt.ExpiresAt > DateTime.UtcNow)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        rt => rt.RevokedAt,
                        DateTime.UtcNow
                    )
                );

            return affectedRows == 1;
        }

        public async Task<int> RevokeFamilyAsync(Guid tokenFamilyId)
        {
            DateTime now = DateTime.UtcNow;

            int affectedRows = await _context.RefreshTokens
                .Where(rt =>
                    rt.TokenFamilyId == tokenFamilyId &&
                    rt.RevokedAt == null)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        rt => rt.RevokedAt,
                        now
                    )
                );

            return affectedRows;
        }
    }
}
