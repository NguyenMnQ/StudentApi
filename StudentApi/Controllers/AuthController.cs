using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApi.DTO_DataTransferObject;
using StudentApi.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [EnableRateLimiting("LoginPolicy")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);

            if (token == null)
            {
                _logger.LogInformation("Login failed for username: {UserName}", dto.UserName);
                return Unauthorized(new { status = 401, message = "Wrong UserName or Password" });
            }

            _logger.LogInformation("Login successful for username: {UserName}", dto.UserName);

            return Ok(token);

        }

        //xem thông tin người dùng đang đăng nhập
        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            var claims = User.Claims.Select(claim => new
            {
                Type = claim.Type,
                Value = claim.Value
            });

            return Ok(claims);
        }

        //người dùng có Claim Department = IT mới được truy cập endpoint
        [HttpGet("it-data")]
        [Authorize(Policy = "ITDepartmentOnly")]
        public IActionResult GetITData()
        {
            return Ok("Welcome to IT Department!");
        }

        [HttpGet("admin-it-data")]
        [Authorize(Policy = "AdminITOnly")]
        public IActionResult GetAdminITData()
        {
            return Ok("Welcome Admin IT!");
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
        {
            var token = await _authService.RefreshAsync(dto);

            if (token == null)
            {
                _logger.LogWarning("Refresh token is invalid or expired.");

                return Unauthorized(new
                {
                    message = "Refresh Token không hợp lệ hoặc đã hết hạn."
                });
            }

            return Ok(new { token });
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto dto)
        {
            bool result = await _authService.LogoutAsync(dto);

            if (!result)
            {
                _logger.LogWarning("Logout failed: invalid or revoked refresh token.");

                return Unauthorized(new
                {
                    message = "Refresh Token không hợp lệ hoặc đã bị thu hồi."
                });
            }

            _logger.LogInformation("User logged out successfully.");

            return Ok(new
            {
                message = "Đăng xuất thành công."
            });
        }
    }
}
