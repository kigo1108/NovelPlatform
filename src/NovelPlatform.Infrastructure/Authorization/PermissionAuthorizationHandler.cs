using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace NovelPlatform.Infrastructure.Authorization
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var permissions = context.User.Claims
                .Where(c => c.Type == "permissions")
                .Select(c => c.Value);
            if (permissions.Contains(requirement.Permission))
            {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }
    }
}
