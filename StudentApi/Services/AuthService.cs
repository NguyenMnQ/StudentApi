using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentApi.DTO_DataTransferObject;

namespace StudentApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<string?> LoginAsync (LoginDto dto)
        {
            await Task.CompletedTask;

            string role;

            if (dto.UserName == "admin" && dto.Password == "123456")
            {
                role = "Admin";
            }
            else if (dto.UserName == "user" && dto.Password == "123456")
            {
                role = "User";
            }
            else
            {
                return null;
            }

            var claims = new List<Claim>
            {
                new Claim (ClaimTypes.Name, dto.UserName),
                new Claim (ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expireMinutes = _configuration["Jwt:ExpireMinutes"];

            if (string.IsNullOrEmpty(expireMinutes))
            {
                throw new Exception("Không tìm thấy cấu hình Jwt:ExpireMinutes");
            }

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(expireMinutes)),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
