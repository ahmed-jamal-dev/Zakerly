using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.RemovePlatformRole;

public class RemovePlatformRoleCommandHandler
    : IRequestHandler<RemovePlatformRoleCommand, RemovePlatformRoleResponse>
{
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IPlatformRoleRepository _platformRoleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public RemovePlatformRoleCommandHandler(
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

    public async Task<RemovePlatformRoleResponse> Handle(
        RemovePlatformRoleCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new RemovePlatformRoleResponse(false, "User not authenticated.");
        }

        // Only SuperAdmin can remove platform roles
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        if (!isSuperAdmin)
        {
            return new RemovePlatformRoleResponse(false, "Only SuperAdmins can remove platform roles.");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new RemovePlatformRoleResponse(false, "User not found.");
        }

        // Check if platform role exists
        var platformRole = await _platformRoleRepository.GetByIdAsync(request.PlatformRoleId, cancellationToken);
        if (platformRole == null)
        {
            return new RemovePlatformRoleResponse(false, "Platform role not found.");
        }

        // Check if user has this role
        var existingRole = await _userPlatformRoleRepository.GetByUserIdAndRoleIdAsync(
            request.UserId, request.PlatformRoleId, cancellationToken);

        if (existingRole == null)
        {
            return new RemovePlatformRoleResponse(false, "User does not have this platform role.");
        }

        // Prevent removing SuperAdmin role from the last SuperAdmin
        if (request.PlatformRoleId == 1) // SuperAdmin
        {
            var superAdmins = await _userPlatformRoleRepository.GetUserIdsByRoleIdAsync(1, cancellationToken);
            if (superAdmins.Count == 1 && superAdmins[0] == request.UserId)
            {
                return new RemovePlatformRoleResponse(false, "Cannot remove SuperAdmin role from the last SuperAdmin.");
            }
        }

        // Remove the role
        await _userPlatformRoleRepository.DeleteAsync(existingRole, cancellationToken);

        // Increment user's permission version to invalidate cached permissions
        user.IncrementPermissionVersion();
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new RemovePlatformRoleResponse(true, $"Platform role '{platformRole.Name}' removed successfully.");
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 1);
    }
}