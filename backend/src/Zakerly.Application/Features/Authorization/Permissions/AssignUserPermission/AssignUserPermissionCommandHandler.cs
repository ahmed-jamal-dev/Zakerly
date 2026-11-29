using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Permissions.AssignUserPermission;

public class AssignUserPermissionCommandHandler
    : IRequestHandler<AssignUserPermissionCommand, AssignUserPermissionResponse>
{
    private readonly IUserPermissionRepository _userPermissionRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public AssignUserPermissionCommandHandler(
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

    public async Task<AssignUserPermissionResponse> Handle(
        AssignUserPermissionCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new AssignUserPermissionResponse(false, "User not authenticated.");
        }

        // Only SuperAdmin can assign user permissions
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        if (!isSuperAdmin)
        {
            return new AssignUserPermissionResponse(false, "Only SuperAdmins can assign user permissions.");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new AssignUserPermissionResponse(false, "User not found.");
        }

        // Check if permission exists
        var permission = await _permissionRepository.GetByIdAsync(request.PermissionId, cancellationToken);
        if (permission == null)
        {
            return new AssignUserPermissionResponse(false, "Permission not found.");
        }

        // Check if user already has this permission
        var existingPermission = await _userPermissionRepository.GetByUserIdAndPermissionIdAsync(
            request.UserId, request.PermissionId, request.CourseId, cancellationToken);

        if (existingPermission != null)
        {
            return new AssignUserPermissionResponse(false, "User already has this permission.");
        }

        // Assign the permission
        var userPermission = new UserPermission(
            request.UserId,
            request.PermissionId,
            _currentUserService.UserId,
            request.CourseId,
            request.ExpiresAt);

        await _userPermissionRepository.AddAsync(userPermission, cancellationToken);

        // Increment user's permission version to invalidate cached permissions
        user.IncrementPermissionVersion();
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new AssignUserPermissionResponse(true, $"Permission '{permission.Key}' assigned successfully.");
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 1);
    }
}