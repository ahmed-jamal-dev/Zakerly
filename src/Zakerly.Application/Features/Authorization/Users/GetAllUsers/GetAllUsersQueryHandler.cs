using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.Users.GetAllUsers;

public class GetAllUsersQueryHandler
    : IRequestHandler<GetAllUsersQuery, GetAllUsersResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly IPlatformRoleRepository _platformRoleRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAllUsersQueryHandler(
        IUserRepository userRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        IPlatformRoleRepository platformRoleRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _platformRoleRepository = platformRoleRepository;
        _currentUserService = currentUserService;
    }

    public async Task<GetAllUsersResponse> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        // Only SuperAdmin and Admin can view all users
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        var isAdmin = await HasAdminRoleAsync(_currentUserService.UserId, cancellationToken);

        if (!isSuperAdmin && !isAdmin)
        {
            throw new ForbiddenException("Only SuperAdmins and Admins can view all users.");
        }

        // Get all users with pagination
        var (users, totalCount) = await _userRepository.GetAllAsync(request.Page, request.PageSize, cancellationToken);

        // Get all platform roles for mapping
        var allPlatformRoles = await _platformRoleRepository.GetAllAsync(cancellationToken);

        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var userRoles = await _userPlatformRoleRepository.GetByUserIdAsync(user.Id, cancellationToken);
            var roleNames = userRoles
                .Join(allPlatformRoles,
                    ur => ur.PlatformRoleId,
                    pr => pr.Id,
                    (ur, pr) => pr.Name)
                .ToList();

            userDtos.Add(new UserDto(
                user.Id,
                user.Email,
                user.FullName,
                user.IsActive,
                user.CreatedAt,
                roleNames));
        }

        return new GetAllUsersResponse(userDtos, totalCount, request.Page, request.PageSize);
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