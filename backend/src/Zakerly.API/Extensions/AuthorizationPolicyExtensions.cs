using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Zakerly.Application.Common.Authorization;
using Zakerly.Infrastructure.Authorization;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.API.Extensions;

public static class AuthorizationPolicyExtensions
{
    public static void AddAuthorizationPolicies(this IServiceCollection services, ZakerlyDbContext dbContext)
    {
        // Get all permissions from database
        var permissions = dbContext.Permissions.AsNoTracking().ToList();

        var authBuilder = services.AddAuthorizationBuilder();
        authBuilder.AddPolicy("SuperAdmin", policy => policy.RequireClaim("role", "SuperAdmin"));
        authBuilder.AddPolicy("Admin", policy => policy.RequireClaim("role", "Admin"));
        authBuilder.AddPolicy("Teacher", policy => policy.RequireClaim("role", "Instructor"));

        // Add dynamic permission policies
        foreach (var permission in permissions)
        {
            var permissionKey = permission.Key;
            authBuilder.AddPolicy($"Permission:{permissionKey}", policy =>
                policy.Requirements.Add(new PermissionRequirement(permissionKey)));
        }
    }
}