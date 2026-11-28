using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Users.GetUserById;

public class GetUserByIdQueryHandler
    : IRequestHandler<GetUserByIdQuery, GetUserByIdResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IPlatformRoleRepository _platformRoleRepository;
    private readonly IUserPermissionRepository _userPermissionRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetUserByIdQueryHandler(
        IUserRepository userRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        IPlatformRoleRepository platformRoleRepository,
        IUserPermissionRepository userPermissionRepository,
        IPermissionRepository permissionRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _platformRoleRepository = platformRoleRepository;
        _userPermissionRepository = userPermissionRepository;
        _permissionRepository = permissionRepository;
        _currentUserService = currentUserService;
    }

    public async Task<GetUserByIdResponse> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        // Users can only view their own profile unless they're SuperAdmin/Admin
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        var isAdmin = await HasAdminRoleAsync(_currentUserService.UserId, cancellationToken);

        if (!isSuperAdmin && !isAdmin && _currentUserService.UserId != request.UserId)
        {
            throw new ForbiddenException("You can only view your own profile.");
        }

        // Get user
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new GetUserByIdResponse(null);
        }

        // Get platform roles
        var userRoles = await _userPlatformRoleRepository.GetByUserIdAsync(user.Id, cancellationToken);
        var allPlatformRoles = await _platformRoleRepository.GetAllAsync(cancellationToken);
        var roleNames = userRoles
            .Join(allPlatformRoles,
                ur => ur.PlatformRoleId,
                pr => pr.Id,
                (ur, pr) => pr.Name)
            .ToList();

        // Get user permissions
        var userPermissions = await _userPermissionRepository.GetByUserIdAsync(user.Id, cancellationToken);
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

        var userDto = new UserDto(
            user.Id,
            user.Email,
            user.FullName,
            user.IsActive,
            user.CreatedAt,
            roleNames,
            permissionDtos);

        return new GetUserByIdResponse(userDto);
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