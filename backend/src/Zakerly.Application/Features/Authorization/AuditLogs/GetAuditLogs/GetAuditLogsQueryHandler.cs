using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;

namespace Zakerly.Application.Features.Authorization.AuditLogs.GetAuditLogs;

public class GetAuditLogsQueryHandler
    : IRequestHandler<GetAuditLogsQuery, GetAuditLogsResponse>
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserPlatformRoleRepository _userPlatformRoleRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAuditLogsQueryHandler(
        IAuditLogRepository auditLogRepository,
        IUserRepository userRepository,
        IUserPlatformRoleRepository userPlatformRoleRepository,
        ICurrentUserService currentUserService)
    {
        _auditLogRepository = auditLogRepository;
        _userRepository = userRepository;
        _userPlatformRoleRepository = userPlatformRoleRepository;
        _currentUserService = currentUserService;
    }

    public async Task<GetAuditLogsResponse> Handle(
        GetAuditLogsQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("User not authenticated.");
        }

        // Only SuperAdmin and Admin can view audit logs
        var isSuperAdmin = await HasSuperAdminRoleAsync(_currentUserService.UserId, cancellationToken);
        var isAdmin = await HasAdminRoleAsync(_currentUserService.UserId, cancellationToken);

        if (!isSuperAdmin && !isAdmin)
        {
            throw new ForbiddenException("Only SuperAdmins and Admins can view audit logs.");
        }

        var auditLogs = await _auditLogRepository.GetFilteredAsync(
            request.ActorUserId,
            request.TargetUserId,
            request.Action,
            request.Page,
            request.PageSize,
            cancellationToken);

        var totalCount = await _auditLogRepository.GetFilteredCountAsync(
            request.ActorUserId,
            request.TargetUserId,
            request.Action,
            cancellationToken);

        // Get actor and target user emails for display
        var actorUserIds = auditLogs.Select(a => a.ActorUserId).Distinct().ToList();
        var targetUserIds = auditLogs.Where(a => a.TargetUserId.HasValue).Select(a => a.TargetUserId!.Value).Distinct().ToList();
        var allUserIds = actorUserIds.Concat(targetUserIds).Distinct().ToList();

        var users = new Dictionary<Guid, string>();
        foreach (var userId in allUserIds)
        {
            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user != null)
            {
                users[userId] = user.Email;
            }
        }

        var auditLogDtos = auditLogs.Select(a => new AuditLogDto(
            a.Id,
            a.ActorUserId,
            users.GetValueOrDefault(a.ActorUserId, "Unknown"),
            a.TargetUserId,
            a.TargetUserId.HasValue ? users.GetValueOrDefault(a.TargetUserId.Value, "Unknown") : null,
            a.Action,
            a.ResourceType,
            a.ResourceId,
            a.MetadataJson,
            a.Result,
            a.IpAddress,
            a.UserAgent,
            a.PreviousHash,
            a.RowHash,
            a.CreatedAt)).ToList();

        return new GetAuditLogsResponse(auditLogDtos, totalCount, request.Page, request.PageSize);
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