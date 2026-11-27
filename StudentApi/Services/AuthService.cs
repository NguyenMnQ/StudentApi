using Microsoft.IdentityModel.Tokens;
using StudentApi.DTO_DataTransferObject;
using StudentApi.Models;
using StudentApi.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace StudentApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ILogger<AuthService> _logger;
        private readonly IWebHostEnvironment _environment;
        public AuthService(IConfiguration configuration,
                            IRefreshTokenService refreshTokenService,
                            IRefreshTokenRepository refreshTokenRepository,
                            ILogger<AuthService> logger,
                            IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _refreshTokenService = refreshTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _logger = logger;
            _environment = environment;
        }
        public async Task<LoginResponseDto?> LoginAsync (LoginDto dto)
        {

            string role;
            string department;

            if (!_environment.IsDevelopment())
            {
                _logger.LogWarning("Demo authentication is disabled outside Development. Username: {UserName}", dto.UserName);

                return null;
            }

            if (dto.UserName == "admin" && dto.Password == "123456")
            {
                role = "Admin";
                department = "IT";
            }
            else if (dto.UserName == "user" && dto.Password == "123456")
            {
                role = "User";
                department = "HR";
            }
            else
            {
                _logger.LogWarning("Authentication failed for username: {UserName}",dto.UserName);

                return null;
            }

            //var claims = new List<Claim>
            //{
            //    new Claim (ClaimTypes.Name, dto.UserName),
            //    new Claim (ClaimTypes.Role, role),
            //    new Claim("Department", department)
            //};

            //var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            //var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //var expireMinutes = _configuration["Jwt:ExpireMinutes"];

            //if (string.IsNullOrEmpty(expireMinutes))
            //{
            //    throw new Exception("Không tìm thấy cấu hình Jwt:ExpireMinutes");
            //}

            //var token = new JwtSecurityToken(
            //    issuer: _configuration["Jwt:Issuer"],
            //    audience: _configuration["Jwt:Audience"],
            //    claims: claims,
            //    expires: DateTime.UtcNow.AddMinutes(double.Parse(expireMinutes)),
            //    signingCredentials: credentials
            //    );

            //string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            string accessToken = GenerateAccessToken(dto.UserName, role, department);

            _logger.LogInformation("User {UserName} logged in successfully.", dto.UserName);

            string refreshToken = _refreshTokenService.GenerateRefreshToken();

            string tokenHash = _refreshTokenService.HashToken(refreshToken);

            Guid tokenFamilyId = Guid.NewGuid();

            var refreshTokenEntity = new RefreshToken
            {
                UserId = dto.UserName,
                TokenHash = tokenHash,
                TokenFamilyId = tokenFamilyId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                RevokedAt = null
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            await _refreshTokenRepository.SaveChangeAsync();

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<LoginResponseDto?> RefreshAsync(RefreshRequestDto dto)
        {
            // 1. Hash Refresh Token nhận được
            string tokenHash = _refreshTokenService.HashToken(dto.RefreshToken);

            // 2. Tìm Refresh Token trong database
            var existingToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

            // 3. Kiểm tra token
            if (existingToken == null)
            {
                _logger.LogWarning("Refresh token not found.");
                return null;
            }

            if (existingToken.RevokedAt != null)
            {
                _logger.LogWarning(
                    "Refresh token reuse detected for UserId: {UserId}, FamilyId: {FamilyId}",
                    existingToken.UserId,
                    existingToken.TokenFamilyId
                );

                int revokedCount = await _refreshTokenRepository.RevokeFamilyAsync(existingToken.TokenFamilyId);

                _logger.LogWarning("Token family revoked. FamilyId: {FamilyId}, RevokedCount: {RevokedCount}", existingToken.TokenFamilyId, revokedCount);

                return null;
            }

            if (existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                _logger.LogWarning("Refresh token expired.");
                return null;
            }

            // 4. Lấy thông tin người dùng
            var userInfo = GetUserInfo(existingToken.UserId);

            if (userInfo == null)
            {
                _logger.LogWarning("User information not found for UserId: {UserId}",existingToken.UserId);

                return null;
            }

            // 5. Tạo Access Token mới
            string accessToken = GenerateAccessToken(existingToken.UserId, userInfo.Value.Role, userInfo.Value.Department);

            // 6. Tạo Refresh Token mới
            string newRefreshToken = _refreshTokenService.GenerateRefreshToken();

            string newTokenHash = _refreshTokenService.HashToken(newRefreshToken);

            var newTokenEntity = new RefreshToken
            {
                UserId = existingToken.UserId,
                TokenHash = newTokenHash,
                TokenFamilyId = existingToken.TokenFamilyId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                RevokedAt = null
            };

            // 7. Rotation trong transaction
            bool rotated =  await _refreshTokenRepository.RotateAsync(existingToken, newTokenEntity);

            if (!rotated)
            {
                var latestToken = await _refreshTokenRepository
                    .GetByTokenHashAsync(tokenHash);

                if (latestToken?.RevokedAt != null)
                {
                    _logger.LogWarning(
                        "Concurrent refresh token reuse detected. UserId: {UserId}, FamilyId: {FamilyId}",
                        latestToken.UserId,
                        latestToken.TokenFamilyId
                    );

                    int revokedCount = await _refreshTokenRepository
                        .RevokeFamilyAsync(latestToken.TokenFamilyId);

                    _logger.LogWarning(
                        "Token family revoked. FamilyId: {FamilyId}, RevokedCount: {RevokedCount}",
                        latestToken.TokenFamilyId,
                        revokedCount
                    );
                }

                return null;
            }

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task<bool> LogoutAsync(LogoutRequestDto dto)
        {
            // 1. Hash Refresh Token nhận từ client
            string tokenHash = _refreshTokenService.HashToken(dto.RefreshToken);

            // 2. Tìm Refresh Token trong database
            var existingToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

            // 3. Kiểm tra token
            if (existingToken == null || existingToken.RevokedAt != null || existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                _logger.LogWarning("Logout failed: refresh token is invalid, revoked or expired.");

                return false;
            }

            // 4. Thu hồi Refresh Token
            existingToken.RevokedAt = DateTime.UtcNow;

            // 5. Lưu thay đổi
            await _refreshTokenRepository.SaveChangeAsync();

            _logger.LogInformation("User logged out successfully.");

            return true;
        }

        private string GenerateAccessToken(string userName, string role, string department)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, role),
                new Claim("Department", department)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var expireMinutes = _configuration["Jwt:ExpireMinutes"];

            if (string.IsNullOrEmpty(expireMinutes))
            {
                throw new Exception(
                    "Không tìm thấy cấu hình Jwt:ExpireMinutes"
                );
            }

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(expireMinutes)
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private (string Role, string Department)? GetUserInfo(string userName)
        {
            if (!_environment.IsDevelopment())
            {
                return null;
            }
            if (userName == "admin")
            {
                return ("Admin", "IT");
            }

            if (userName == "user")
            {
                return ("User", "HR");
            }

            return null;
        }
    }
}
