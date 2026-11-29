using Microsoft.AspNetCore.Authorization;

namespace Zakerly.Application.Common.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string PermissionKey { get; }
    public object? Resource { get; }

    public PermissionRequirement(string permissionKey, object? resource = null)
    {
        PermissionKey = permissionKey;
        Resource = resource;
    }
}