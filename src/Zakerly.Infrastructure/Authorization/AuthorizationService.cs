using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Entities;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Authorization;

public class AuthorizationService : IAuthorizationService
{
    private readonly ZakerlyDbContext _dbContext;
    private readonly IPermissionCache _permissionCache;

    public AuthorizationService(ZakerlyDbContext dbContext, IPermissionCache permissionCache)
    {
        _dbContext = dbContext;
        _permissionCache = permissionCache;
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permissionKey, object? resource = null)
    {
        // Check cache first
        var cacheKey = $"{userId}:{permissionKey}:{resource?.GetHashCode() ?? 0}";
        var cached = await _permissionCache.GetAsync<bool?>(cacheKey);
        if (cached.HasValue)
        {
            return cached.Value;
        }

        // Get user's permission version for cache invalidation
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null || !user.IsActive)
        {
            await _permissionCache.SetAsync(cacheKey, false, TimeSpan.FromMinutes(5));
            return false;
        }

        bool hasPermission = false;

        // 1. Check if user is SuperAdmin (has all permissions)
        var isSuperAdmin = await HasPlatformRoleAsync(userId, "SuperAdmin");
        if (isSuperAdmin)
        {
            hasPermission = true;
        }
        else
        {
            // 2. Check platform-level permissions (RolePermissions + UserPermissions with CourseId = null)
            hasPermission = await CheckPlatformPermissionAsync(userId, permissionKey);

            // 3. If not found and resource is course-scoped, check course-level permissions
            if (!hasPermission && resource != null)
            {
                hasPermission = await CheckCoursePermissionAsync(userId, permissionKey, resource);
            }
        }

        // Cache the result with user's permission version for invalidation
        await _permissionCache.SetAsync(cacheKey, hasPermission, TimeSpan.FromMinutes(15), user.PermissionVersion);

        return hasPermission;
    }

    private async Task<bool> CheckPlatformPermissionAsync(Guid userId, string permissionKey)
    {
        // Check UserPermissions with platform scope (CourseId = null)
        var userPermission = await _dbContext.UserPermissions
            .AsNoTracking()
            .Include(up => up.Permission)
            .AnyAsync(up => up.UserId == userId
                && up.CourseId == null
                && up.Permission.Key == permissionKey
                && (!up.ExpiresAt.HasValue || up.ExpiresAt.Value > DateTime.UtcNow));

        if (userPermission)
        {
            return true;
        }

        // Check RolePermissions via UserPlatformRoles
        var rolePermission = await _dbContext.UserPlatformRoles
            .AsNoTracking()
            .Join(_dbContext.RolePermissions,
                upr => upr.PlatformRoleId,
                rp => rp.PlatformRoleId,
                (upr, rp) => new { upr.UserId, rp.PermissionId })
            .Join(_dbContext.Permissions,
                x => x.PermissionId,
                p => p.Id,
                (x, p) => new { x.UserId, p.Key })
            .AnyAsync(x => x.UserId == userId && x.Key == permissionKey);

        return rolePermission;
    }

    private async Task<bool> CheckCoursePermissionAsync(Guid userId, string permissionKey, object resource)
    {
        Guid? courseId = null;

        // Extract course ID from resource
        if (resource is Guid resourceId)
        {
            courseId = resourceId;
        }
        else if (resource is Course course)
        {
            courseId = course.Id;
        }
        else if (resource is Lesson lesson)
        {
            courseId = lesson.CourseId;
        }
        else if (resource is Assignment assignment)
        {
            courseId = assignment.CourseId;
        }
        else if (resource is Submission submission)
        {
            // Need to load assignment to get course
            var assignmentCourseId = await _dbContext.Assignments
                .AsNoTracking()
                .Where(a => a.Id == submission.AssignmentId)
                .Select(a => a.CourseId)
                .FirstOrDefaultAsync();
            courseId = assignmentCourseId;
        }
        else if (resource is CourseMembership membership)
        {
            courseId = membership.CourseId;
        }
        else if (resource is Enrollment enrollment)
        {
            courseId = enrollment.CourseId;
        }

        if (!courseId.HasValue)
        {
            return false;
        }

        // Check if user is a Teacher in this course (course membership)
        var isTeacher = await _dbContext.CourseMemberships
            .AsNoTracking()
            .AnyAsync(cm => cm.UserId == userId
                && cm.CourseId == courseId.Value
                && cm.CourseRoleId == 1 // Teacher
                && cm.IsActive);

        // Check if user is a Student in this course
        var isStudent = await _dbContext.CourseMemberships
            .AsNoTracking()
            .AnyAsync(cm => cm.UserId == userId
                && cm.CourseId == courseId.Value
                && cm.CourseRoleId == 2 // Student
                && cm.IsActive);

        // Also check Enrollments table for students
        if (!isStudent)
        {
            isStudent = await _dbContext.Enrollments
                .AsNoTracking()
                .AnyAsync(e => e.StudentId == userId && e.CourseId == courseId.Value);
        }

        // Check course-scoped UserPermissions
        var coursePermission = await _dbContext.UserPermissions
            .AsNoTracking()
            .Include(up => up.Permission)
            .AnyAsync(up => up.UserId == userId
                && up.CourseId == courseId.Value
                && up.Permission.Key == permissionKey
                && (!up.ExpiresAt.HasValue || up.ExpiresAt.Value > DateTime.UtcNow));

        if (coursePermission)
        {
            return true;
        }

        // Check platform-level permission with membership check
        // For permissions that require membership check, verify user has appropriate membership
        var permission = await _dbContext.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Key == permissionKey);

        if (permission == null)
        {
            return false;
        }

        // If permission requires membership check, verify membership
        if (permission.RequiresMembershipCheck)
        {
            // Teachers can do teacher actions, students can do student actions
            if (isTeacher)
            {
                // Check if user has platform-level permission via RolePermissions
                var platformPerm = await CheckPlatformPermissionAsync(userId, permissionKey);
                if (platformPerm) return true;
            }
            else if (isStudent)
            {
                // Students can only do student actions (submit, view own submissions, etc.)
                var platformPerm = await CheckPlatformPermissionAsync(userId, permissionKey);
                if (platformPerm) return true;
            }
            return false;
        }

        // If permission requires ownership check, verify ownership
        if (permission.RequiresOwnershipCheck)
        {
            // This is handled at the resource level in specific handlers
            return false;
        }

        return false;
    }

    public async Task<int> GetPermissionVersionAsync(Guid userId)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.PermissionVersion)
            .FirstOrDefaultAsync();

        return user;
    }

    public async Task<bool> HasPlatformRoleAsync(Guid userId, string roleName)
    {
        var roleId = roleName switch
        {
            "SuperAdmin" => 1,
            "Admin" => 2,
            _ => throw new ArgumentException($"Unknown platform role: {roleName}")
        };

        return await _dbContext.UserPlatformRoles
            .AsNoTracking()
            .AnyAsync(upr => upr.UserId == userId && upr.PlatformRoleId == roleId);
    }
}