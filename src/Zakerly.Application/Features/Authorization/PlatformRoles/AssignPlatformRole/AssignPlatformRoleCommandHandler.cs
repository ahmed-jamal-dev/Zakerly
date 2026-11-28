using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.AssignPlatformRole;

public class AssignPlatformRoleCommandHandler
    : IRequestHandler<AssignPlatformRoleCommand, AssignPlatformRoleResponse>
{
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IPlatformRoleRepository _platformRoleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public AssignPlatformRoleCommandHandler(
        IUserPlatformRoleRepository userPlatformRoleRepository,
        IPlatformRoleRepository platformRoleRepository,
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _platformRoleRepository = platformRoleRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<AssignPlatformRoleResponse> Handle(
        AssignPlatformRoleCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new AssignPlatformRoleResponse(false, "User not authenticated.");
        }

        // Only SuperAdmin can assign platform roles
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        if (!isSuperAdmin)
        {
            return new AssignPlatformRoleResponse(false, "Only SuperAdmins can assign platform roles.");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new AssignPlatformRoleResponse(false, "User not found.");
        }

        // Check if platform role exists
        var platformRole = await _platformRoleRepository.GetByIdAsync(request.PlatformRoleId, cancellationToken);
        if (platformRole == null)
        {
            return new AssignPlatformRoleResponse(false, "Platform role not found.");
        }

        // Check if user already has this role
        var existingRole = await _userPlatformRoleRepository.GetByUserIdAndRoleIdAsync(
            request.UserId, request.PlatformRoleId, cancellationToken);

        if (existingRole != null)
        {
            return new AssignPlatformRoleResponse(false, "User already has this platform role.");
        }

        // Assign the role
        var userPlatformRole = new UserPlatformRole(request.UserId, request.PlatformRoleId, _currentUserService.UserId);
        await _userPlatformRoleRepository.AddAsync(userPlatformRole, cancellationToken);

        // Increment user's permission version to invalidate cached permissions
        user.IncrementPermissionVersion();
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new AssignPlatformRoleResponse(true, $"Platform role '{platformRole.Name}' assigned successfully.");
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        // SuperAdmin has PlatformRoleId = 1
        return roles.Any(r => r.PlatformRoleId == 1);
    }
}