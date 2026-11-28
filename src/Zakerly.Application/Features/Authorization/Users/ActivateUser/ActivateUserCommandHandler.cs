using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Users.ActivateUser;

public class ActivateUserCommandHandler
    : IRequestHandler<ActivateUserCommand, ActivateUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly ICurrentUserService _currentUserService;

    public ActivateUserCommandHandler(
        IUserRepository userRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ActivateUserResponse> Handle(
        ActivateUserCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new ActivateUserResponse(false, "User not authenticated.");
        }

        // Only SuperAdmin can activate/deactivate users
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        if (!isSuperAdmin)
        {
            return new ActivateUserResponse(false, "Only SuperAdmins can activate users.");
        }

        // Check if user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new ActivateUserResponse(false, "User not found.");
        }

        // Activate the user
        user.Activate();
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new ActivateUserResponse(true, "User activated successfully.");
    }

    private async Task<bool> HasSuperAdminRoleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await _userPlatformRoleRepository.GetByUserIdAsync(userId, cancellationToken);
        return roles.Any(r => r.PlatformRoleId == 1);
    }
}