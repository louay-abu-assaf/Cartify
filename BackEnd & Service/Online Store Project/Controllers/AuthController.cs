using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_Project.DOTs.Auth;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Online_Store_Project.Controllers
{
    [Authorize]
    [Route("api/Auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService; 
        private readonly IConfiguration _configuration;

        public AuthController(ILogger<AuthController> logger, IUserService userService, ITokenService tokenService,IConfiguration configuration)
        {
            _logger = logger;
            _userService = userService;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [EnableRateLimiting("AuthLimiter")]

        public async Task<IActionResult> Login([FromBody] Online_Store_Project.DOTs.Auth.LoginRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            // 3. إضافة await
            var User = await _userService.GetUserByEmailAsync(request.Email);

            if (User == null)
            {
                _logger.LogWarning($"Failed login attempt (email not found). Email={request.Email}, IP={ip}");
                return Unauthorized(new { message = "Invalid credentials" }); 
            }

            bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, User.PasswordHash);

            if (!isValidPassword)
            {
                _logger.LogWarning($"Failed login attempt (invalid password). Email={request.Email}, IP={ip}");
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, User.UserID.ToString()),
                new Claim(ClaimTypes.Email, User.Email),
                new Claim(ClaimTypes.Role, User.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT_SECRET_KEY"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "OnlineStoreApi", // غيرتها لاسم مشروعك بدلاً من StudentApi
                audience: "OnlineStoreUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30), // الـ JWT يعيش 30 دقيقة
                signingCredentials: creds
            );

            var accesstoken = new JwtSecurityTokenHandler().WriteToken(token);

            // توليد الـ Refresh Token
            var RefreshToken = GenerateRefreshToken();
            var RefreshExpires =  DateTime.UtcNow.AddDays(7); // يعيش 7 أيام

            // 4. استخدام الـ TokenService لحفظه في الداتابيز باستخدام الإجراء المخزن (Stored Procedure)
            await _tokenService.InsertToken(User.UserID, RefreshToken, RefreshExpires);

            _logger.LogInformation($"User logged in successfully. Email={request.Email}, IP={ip}");

            // 5. إرجاع النتيجة الصحيحة وحذف الـ return المكرر
            // في نهاية دالة Login داخل AuthController
            return Ok(new clsLoginResponse(
                Success: true,
                Message: "Login successful",
                Token: accesstoken,
                RefreshToken: RefreshToken,
                UserID: User.UserID,
                FullName: User.FullName,
                Role: User.Role
            ));

        }


        [AllowAnonymous]
        [HttpPost("refresh")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> Refresh([FromBody] Online_Store_Project.DOTs.Auth.RefreshRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var newRefreshToken = GenerateRefreshToken();
            var newExpires = DateTime.Now.AddDays(7);

            // التحقق من التوكن القديم وإصدار الجديد
            var rotateResult = await _tokenService.ValidateAndRotateToken(request.RefreshToken, newRefreshToken, newExpires);

            if (rotateResult == null)
            {
                _logger.LogWarning($"Refresh failed (Invalid/Revoked/Expired Token). IP={ip}");
                return Unauthorized(new { message = "Invalid, expired, or revoked refresh token." });
            }

            // 👈 نستخدم الـ UserId الموثوق القادم من قاعدة البيانات بدلاً من الإيميل
            var User = await _userService.GetUserByIdAsync(rotateResult.UserID);

            if (User == null)
            {
                _logger.LogWarning($"User not found during refresh. UserID={rotateResult.UserID}, IP={ip}");
                return Unauthorized(new { message = "User not found." });
            }

            var claims = new[]
            {
       new Claim(ClaimTypes.NameIdentifier, User.UserID.ToString()),
       new Claim(ClaimTypes.Email, User.Email),
       new Claim(ClaimTypes.Role, User.Role) // أو rotateResult.Role
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT_SECRET_KEY"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "OnlineStoreApi",
                audience: "OnlineStoreUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            var newAccessToken = new JwtSecurityTokenHandler().WriteToken(token);

            _logger.LogInformation($"Token refreshed successfully. UserID={User.UserID}, IP={ip}");

            return Ok(new
            {
                message = "Token refreshed successfully",
                token = newAccessToken,
                refreshToken = newRefreshToken
            });
        }
        [AllowAnonymous]
        [HttpPost("register")]
        [EnableRateLimiting("AuthLimiter")]
        public async Task<IActionResult> Register([FromBody] clsUserRegisterRequest request)
        {
            var existingUser = await _userService.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return BadRequest(new { message = "Email is already registered." });
            }

            var newUserId = await _userService.RegisterCustomerAsync(request);

            if (newUserId > 0)
            {
                return Ok(new { message = "User registered successfully." });
            }

            return StatusCode(500, new { message = "An error occurred while creating the user." });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var isRevoked = await _tokenService.RevokeToken(request.RefreshToken);

            if (isRevoked)
            {
                _logger.LogInformation($"User {userIdClaim} logged out successfully.");
                return Ok(new { message = "Logged out successfully." });
            }

            return BadRequest(new { message = "Invalid or already revoked token." });
        }


        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }



}