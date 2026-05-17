using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

public class UserOwnerOrAdminHandler : AuthorizationHandler<UserOwnerOrAdminRequirement, int>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, UserOwnerOrAdminRequirement requirement, int targetUserId)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // 2. إذا كان User عادي، نتأكد أن الـ ID المطلوب هو نفسه الـ ID الخاص به
        var currentUserIdStr = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(currentUserIdStr, out int currentUserId) && currentUserId == targetUserId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}