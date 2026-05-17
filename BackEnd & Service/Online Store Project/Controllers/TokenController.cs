using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Online_Store_Buisness_Tire.Interfaces;

namespace Online_Store_Project.Controllers
{
    [Authorize]
    [Route("api/Token")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly ITokenService tokenService;

        public TokenController(ITokenService tokenService)
        {
            this.tokenService = tokenService;
        }

        // ==========================================
        // 1. قسم الإدارة (Admin Only)
        // ==========================================

        [Authorize(Roles = "Admin")]
        [HttpPost("Insert")]
        public async Task<IActionResult> InsertToken([FromBody] InsertTokenRequest request)
        {
            var result = await tokenService.InsertToken(request.UserId, request.Token, request.ExpirDate);
            if (result > 0) return Ok(new { message = "Token inserted successfully.", TokenID = result });
            return BadRequest(new { message = "Failed to insert token." });
        }
        

        // ---------------------------------------------------------------


        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{RefreshTokenID}")]
        public async Task<IActionResult> DeleteToken(string RefreshTokenID)
        {
            var result = await tokenService.DeleteToken(RefreshTokenID);
            if (result) return Ok(new { message = "Token deleted successfully." });
            return NotFound(new { message = "Failed to delete token." });
        }


        // ---------------------------------------------------------------



        [Authorize(Roles = "Admin")]
        [HttpGet("GetByToken/{token}")]
        public async Task<IActionResult> GetTokenInfoByToken(string token)
        {
            var result = await tokenService.GetTokenInfoByToken(token);
            if (result != null) return Ok(result);
            return NotFound(new { message = "Token not found." });
        }


        // ---------------------------------------------------------------


        [Authorize(Roles = "Admin")]
        [HttpPost("Revoke/{RefreshTokenID}")]
        public async Task<IActionResult> RevokeToken(string RefreshTokenID)
        {
            var result = await tokenService.RevokeToken(RefreshTokenID);
            if (result) return Ok(new { message = "Token revoked successfully." });
            return NotFound(new { message = "Failed to revoke token." });
        }


        // ---------------------------------------------------------------


        // ==========================================
        // 2. قسم المستخدم (تطبيق حماية IDOR)
        // ==========================================

        [Authorize(Roles = "Admin,User")]
        [HttpGet("GetByUserId/{userId}")]
        public async Task<IActionResult> GetTokensInfoByUserId(int userId, [FromServices] IAuthorizationService authService)
        {
            // منع المستخدم من رؤية جلسات مستخدم آخر!
            var authResult = await authService.AuthorizeAsync(User, userId, "UserOwnerOrAdmin");
            if (!authResult.Succeeded) return Forbid();

            var result = await tokenService.GetTokensInfoByUserId(userId);

            if (result != null)
                return Ok(result);
            return NotFound(new { message = "No tokens found for the specified user." });
        }


        // ---------------------------------------------------------------


        [Authorize(Roles = "Admin,User")]
        [HttpPost("RevokeAll/{userId}")]
        public async Task<IActionResult> RevokeTokensAllByUserID(int userId, [FromServices] IAuthorizationService authService)
        {
            // منع المستخدم من تسجيل خروج مستخدم آخر!
            var authResult = await authService.AuthorizeAsync(User, userId, "UserOwnerOrAdmin");
            if (!authResult.Succeeded) return Forbid();

            var result = await tokenService.RevokeTokensAllByUserID(userId);
            if (result) return Ok(new { message = "All tokens revoked successfully for the user." });
            return NotFound(new { message = "Failed to revoke tokens for the user." });
        }


        // ---------------------------------------------------------------


        // ==========================================
        // 3. قسم التجديد (Allow Anonymous)
        // ==========================================

        [AllowAnonymous] 
        [HttpPost("Rotate")]
        public async Task<IActionResult> ValidateAndRotateToken([FromBody] RotateTokenRequest request)
        {
            var result = await tokenService.ValidateAndRotateToken(request.OldToken, request.NewToken, request.NewExpires);
            if (result != null) return Ok(result);
            return BadRequest(new { message = "Failed to validate and rotate token." });
        }
    }

    public class InsertTokenRequest { public int UserId { get; set; } public string Token { get; set; } public DateTime ExpirDate { get; set; } }
    public class RotateTokenRequest { public string OldToken { get; set; } public string NewToken { get; set; } public DateTime NewExpires { get; set; } }
}