using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Permissions.RemoveUserPermission;

public class RemoveUserPermissionCommandHandler
    : IRequestHandler<RemoveUserPermissionCommand, RemoveUserPermissionResponse>
{
    private readonly IUserPermissionRepository _userPermissionRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public RemoveUserPermissionCommandHandler(
        IUserPermissionRepository userPermissionRepository,
        IPermissionRepository permissionRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _userPermissionRepository = userPermissionRepository;
        _permissionRepository = permissionRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<RemoveUserPermissionResponse> Handle(
        RemoveUserPermissionCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new RemoveUserPermissionResponse(false, "User not authenticated.");
        }

        // Only SuperAdmin can remove user permissions
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        if (!isSuperAdmin)
        {
            return new RemoveUserPermissionResponse(false, "Only SuperAdmins can remove user permissions.");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new RemoveUserPermissionResponse(false, "User not found.");
        }

        // Check if permission exists
        var permission = await _permissionRepository.GetByIdAsync(request.PermissionId, cancellationToken);
        if (permission == null)
        {
            return new RemoveUserPermissionResponse(false, "Permission not found.");
        }

        // Check if user has this permission
        var existingPermission = await _userPermissionRepository.GetByUserIdAndPermissionIdAsync(
            request.UserId, request.PermissionId, request.CourseId, cancellationToken);

        if (existingPermission == null)
        {
            return new RemoveUserPermissionResponse(false, "User does not have this permission.");
        }

        // Remove the permission
        await _userPermissionRepository.DeleteAsync(existingPermission, cancellationToken);

        // Increment user's permission version to invalidate cached permissions
        user.IncrementPermissionVersion();
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new RemoveUserPermissionResponse(true, $"Permission '{permission.Key}' removed successfully.");
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 1);
    }
}