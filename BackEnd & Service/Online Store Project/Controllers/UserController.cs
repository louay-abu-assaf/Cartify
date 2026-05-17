using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Online_Store_Buisness_Tire.Interfaces;
using  ContractsLayer.OnlineStore.Shared.DTOs;

[Route("api/[controller]")] 
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [Authorize(Roles = "Admin")] // فقط مدير النظام يمكنه الوصول لهذا الـ Endpoint
    [HttpGet("All", Name = "GetAllUsers")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllUsers(int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            var users = await _userService.GetAllUsersAsync(pageNumber, pageSize);

            if (users == null || !users.Any())
                return NotFound("No users found.");

            // نصيحة أمنية: يفضل هنا تحويل users إلى DTO جديد لا يحتوي على حقل PasswordHash
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }


    // -----------------------------------------------------------------------------------------------------


    [Authorize(Roles = "Admin,User")] // كل من مدير النظام والزبون العادي يمكنهم الوصول لهذا الـ Endpoint
    [HttpGet("{id}", Name = "GetUserById")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserById(int id, [FromServices] IAuthorizationService authorizationService)
    {
        var result = await authorizationService.AuthorizeAsync(User, id, "UserOwnerOrAdmin");
        if (!result.Succeeded) return Forbid();

        var user = await _userService.GetUserByIdAsync(id);
        if (user == null) return NotFound($"User with ID {id} not found.");
        return Ok(user);
    }


    // -----------------------------------------------------------------------------------------------------


    [Authorize(Roles = "Admin,User")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("ByEmail/{email}", Name = "GetUserByEmail")]
    public async Task<IActionResult> GetUserByEmail(string email, [FromServices] IAuthorizationService authorizationService)
    {
        var user = await _userService.GetUserByEmailAsync(email);

        var result = await authorizationService.AuthorizeAsync(User, user.UserID, "UserOwnerOrAdmin");
        if (!result.Succeeded) return Forbid();

        if (user == null) return NotFound("User not found.");

        return Ok(user);
    }


    // -----------------------------------------------------------------------------------------------------
    [EnableRateLimiting("AuthLimiter")]
    [AllowAnonymous] // مسموح لأي شخص الدخول هنا
    [HttpPost("Register", Name = "RegisterCustomer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(clsUserRegisterRequest request)
    {
        try
        {
            // نمرر الطلب الخاص بالزبون العادي
            int newUserId = await _userService.RegisterCustomerAsync(request);

            if (newUserId > 0)
                return CreatedAtAction(nameof(GetUserById), new { id = newUserId }, new { message = "Customer account created", id = newUserId });

            return BadRequest("Failed to register.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }



    // -----------------------------------------------------------------------------------------------------


    // 2. Endpoint محمي خاص بمدير النظام فقط
    [Authorize(Roles = "Admin")] // فقط مدير النظام يمكنه الوصول لهذا الـ Endpoint
    [HttpPost("Admin/Add", Name = "AddUserByAdmin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddUserByAdmin(clsAdminCreateUserRequest request)
    {
        try
        {
            // نمرر الطلب الخاص بالآدمن (والذي يحتوي على Role)
            int newUserId = await _userService.CreateUserByAdminAsync(request);

            if (newUserId > 0)
                return CreatedAtRoute("GetUserById", new { id = newUserId }, new { message = "User created successfully by Admin", id = newUserId });

            return BadRequest("Failed to add user.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }


    // -----------------------------------------------------------------------------------------------------

    // 1. Endpoint للزبون العادي لتحديث بياناته
    [Authorize (Roles = "User")] // فقط الزبون العادي يمكنه الوصول لهذا الـ Endpoint
    [HttpPut("{id}/Profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProfile(int id, clsUserProfileUpdateRequest request,[FromServices] IAuthorizationService authorizationService)
    {
        // حماية إضافية: التأكد أن المستخدم يعدل حسابه هو فقط وليس حساب غيره!
        // (يمكنك جلب ID المستخدم من الـ Token ومقارنته مع الـ id المرسل)

        var result = await authorizationService.AuthorizeAsync(User, id, "UserOwnerOrAdmin");
        if (!result.Succeeded)
            return Forbid();

        bool isUpdated = await _userService.UpdateUserProfileAsync(id, request);

        if (isUpdated)
            return Ok(new { message = "Profile updated successfully." });

        return BadRequest("Failed to update profile.");
    }


    // -----------------------------------------------------------------------------------------------------


    [Authorize(Roles = "Admin")]
    [HttpPut("Admin/Update/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateUserByAdmin(int id, clsAdminUserUpdateRequest request)
    {
        bool isUpdated = await _userService.UpdateUserByAdminAsync(id, request);

        if (isUpdated)
            return Ok(new { message = "User updated successfully by Admin." });

        return BadRequest("Failed to update user.");
    }


    // -----------------------------------------------------------------------------------------------------


    [Authorize(Roles = "User,Admin")] // يمكن للزبون العادي ومدير النظام الوصول لهذا الـ Endpoint
    [HttpPatch("UpdatePassword/{id}", Name = "UpdatePassword")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdatePassword(int id, [FromBody] string newPassword,[FromServices] IAuthorizationService authorizationService)
    {
        
        var Authresult = await authorizationService.AuthorizeAsync(User, id, "UserOwnerOrAdmin");
        if (!Authresult.Succeeded)
            return Forbid();

        try
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                return BadRequest("Password cannot be empty.");

            bool result = await _userService.UpdateUserPasswordAsync(id, newPassword);

            if (result)
                return Ok("Password updated successfully.");

            return NotFound("User not found or failed to update.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }


    // -----------------------------------------------------------------------------------------------------

    [Authorize(Roles = "Admin")]
    [HttpDelete("Delete/{id}", Name = "DeleteUser")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var result = await _userService.DeleteUserAsync(id);

            if (result)
                return Ok(new { message = "User deleted successfully." });

            return NotFound($"User with ID {id} not found.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Error deleting user", details = ex.Message });
        }
    }


    // -----------------------------------------------------------------------------------------------------


}