using MediatR;

namespace Zakerly.Application.Features.Authorization.AuditLogs.GetAuditLogs;

public record GetAuditLogsQuery(
    int Page = 1,
    int PageSize = 20,
    Guid? ActorUserId = null,
    Guid? TargetUserId = null,
    string? Action = null) : IRequest<GetAuditLogsResponse>;