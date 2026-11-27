using System.Security.Cryptography;
using System.Text;

namespace StudentApi.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        public string GenerateRefreshToken()
        {
            byte[] randomBytes = new byte[64];

            RandomNumberGenerator.Fill(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }

        public string HashToken(string token)
        {
            byte[] hashBytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(token)
            );

            return Convert.ToHexString(hashBytes);
        }
    }
}
