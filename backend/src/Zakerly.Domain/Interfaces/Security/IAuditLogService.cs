namespace Zakerly.Domain.Interfaces.Security;

public interface IAuditLogService
{
    Task LogAsync(
        Guid actorUserId,
        string action,
        string result,
        Guid? targetUserId = null,
        string? resourceType = null,
        Guid? resourceId = null,
        object? metadata = null,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default);
}