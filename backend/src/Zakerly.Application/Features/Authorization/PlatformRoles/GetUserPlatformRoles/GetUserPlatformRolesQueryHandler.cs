using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.GetUserPlatformRoles;

public class GetUserPlatformRolesQueryHandler
    : IRequestHandler<GetUserPlatformRolesQuery, GetUserPlatformRolesResponse>
{
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IPlatformRoleRepository _platformRoleRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetUserPlatformRolesQueryHandler(
        IUserPlatformRoleRepository userPlatformRoleRepository,
        IPlatformRoleRepository platformRoleRepository,
        ICurrentUserService currentUserService)
    {
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _platformRoleRepository = platformRoleRepository;
        _currentUserService = currentUserService;
    }

    public async Task<GetUserPlatformRolesResponse> Handle(
        GetUserPlatformRolesQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        // Users can only view their own roles unless they're SuperAdmin/Admin
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        var isAdmin = await HasAdminRoleAsync(_currentUserService.UserId, cancellationToken);

        if (!isSuperAdmin && !isAdmin && _currentUserService.UserId != request.UserId)
        {
            throw new ForbiddenException("You can only view your own platform roles.");
        }

        var userRoles = await _userPlatformRoleRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        var platformRoles = await _platformRoleRepository.GetAllAsync(cancellationToken);

        var roleDtos = userRoles
            .Join(platformRoles,
                ur => ur.PlatformRoleId,
                pr => pr.Id,
                (ur, pr) => new PlatformRoleDto(pr.Id, pr.Name, pr.Description))
            .ToList();

        return new GetUserPlatformRolesResponse(roleDtos);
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