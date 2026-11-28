using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Users.DeactivateUser;

public class DeactivateUserCommandHandler
    : IRequestHandler<DeactivateUserCommand, DeactivateUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeactivateUserCommandHandler(
        IUserRepository userRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _currentUserService = currentUserService;
    }

    public async Task<DeactivateUserResponse> Handle(
        DeactivateUserCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new DeactivateUserResponse(false, "User not authenticated.");
        }

        // Only SuperAdmin can activate/deactivate users
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        if (!isSuperAdmin)
        {
            return new DeactivateUserResponse(false, "Only SuperAdmins can deactivate users.");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new DeactivateUserResponse(false, "User not found.");
        }

        // Prevent deactivating the last SuperAdmin
        if (await IsLastSuperAdminAsync(request.UserId, cancellationToken))
        {
            return new DeactivateUserResponse(false, "Cannot deactivate the last SuperAdmin.");
        }

        // Deactivate the user
        user.Deactivate();
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new DeactivateUserResponse(true, "User deactivated successfully.");
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 1);
    }

    private async Task<bool> IsLastSuperAdminAsync(Guid userId, CancellationToken cancellationToken)
    {
        var superAdmins = await _userPlatformRoleRepository.GetUserIdsByRoleIdAsync(1, cancellationToken);
        return superAdmins.Count == 1 && superAdmins[0] == userId;
    }
}