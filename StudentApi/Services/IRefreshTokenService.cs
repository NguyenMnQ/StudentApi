namespace StudentApi.Services
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();

        string HashToken(string token);
    }
}
