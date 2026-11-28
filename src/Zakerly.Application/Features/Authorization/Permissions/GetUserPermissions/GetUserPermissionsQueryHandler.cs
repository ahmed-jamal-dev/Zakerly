using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Permissions.GetUserPermissions;

public class GetUserPermissionsQueryHandler
    : IRequestHandler<GetUserPermissionsQuery, GetUserPermissionsResponse>
{
    private readonly IUserPermissionRepository _userPermissionRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetUserPermissionsQueryHandler(
        IUserPermissionRepository userPermissionRepository,
        IPermissionRepository permissionRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        ICurrentUserService currentUserService)
    {
        _userPermissionRepository = userPermissionRepository;
        _permissionRepository = permissionRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _currentUserService = currentUserService;
    }

    public async Task<GetUserPermissionsResponse> Handle(
        GetUserPermissionsQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        // Users can only view their own permissions unless they're SuperAdmin/Admin
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        var isAdmin = await HasAdminRoleAsync(_currentUserService.UserId, cancellationToken);

        if (!isSuperAdmin && !isAdmin && _currentUserService.UserId != request.UserId)
        {
            throw new ForbiddenException("You can only view your own permissions.");
        }

        var userPermissions = await _userPermissionRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        var allPermissions = await _permissionRepository.GetAllAsync(cancellationToken);

        var permissionDtos = userPermissions
            .Join(allPermissions,
                up => up.PermissionId,
                p => p.Id,
                (up, p) => new UserPermissionDto(
                    p.Id,
                    p.Key,
                    p.Description,
                    up.CourseId,
                    up.ExpiresAt))
            .Where(dto => !dto.ExpiresAt.HasValue || dto.ExpiresAt.Value > DateTime.UtcNow)
            .ToList();

        return new GetUserPermissionsResponse(permissionDtos);
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 1);
    }

    private async Task<bool> HasAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 2);
    }
}