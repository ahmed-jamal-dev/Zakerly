namespace Zakerly.Application.Features.Authorization.AuditLogs.GetAuditLogs;

public record GetAuditLogsResponse(List<AuditLogDto> AuditLogs, int TotalCount, int Page, int PageSize);

public record AuditLogDto(
    Guid Id,
    Guid ActorUserId,
    string ActorUserEmail,
    Guid? TargetUserId,
    string? TargetUserEmail,
    string Action,
    string? ResourceType,
    Guid? ResourceId,
    string? MetadataJson,
    string Result,
    string? IpAddress,
    string? UserAgent,
    string PreviousHash,
    string RowHash,
    DateTime CreatedAt);