using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Zakerly.Application.Common.Authorization;
using Zakerly.Application.Common.Interfaces;

namespace Zakerly.Infrastructure.Authorization;

public class PermissionRequirementHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly Zakerly.Application.Common.Interfaces.IAuthorizationService _authorizationService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PermissionRequirementHandler(
        Zakerly.Application.Common.Interfaces.IAuthorizationService authorizationService,
        IHttpContextAccessor httpContextAccessor)
    {
        _authorizationService = authorizationService;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return;
        }

        // Check if user's permission version matches the token's version
        var tokenPermVersionClaim = context.User.FindFirst("perm_ver");
        if (tokenPermVersionClaim != null && int.TryParse(tokenPermVersionClaim.Value, out var tokenPermVersion))
        {
            var currentPermVersion = await _authorizationService.GetPermissionVersionAsync(userId);
            if (tokenPermVersion != currentPermVersion)
            {
                // Permission version mismatch - deny access
                return;
            }
        }

        var hasPermission = await _authorizationService.HasPermissionAsync(userId, requirement.PermissionKey, requirement.Resource);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }
    }
}