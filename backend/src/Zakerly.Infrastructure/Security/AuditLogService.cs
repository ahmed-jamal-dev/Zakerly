using System.Text.Json;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Domain.Interfaces.Security;

namespace Zakerly.Infrastructure.Security;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task LogAsync(
        Guid actorUserId,
        string action,
        string result,
        Guid? targetUserId = null,
        string? resourceType = null,
        Guid? resourceId = null,
        object? metadata = null,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        var previousHash = await GetLastRowHashAsync(cancellationToken);
        var metadataJson = metadata != null ? JsonSerializer.Serialize(metadata) : null;

        var auditLog = new AuditLog(
            actorUserId,
            action,
            result,
            targetUserId,
            resourceType,
            resourceId,
            metadataJson,
            ipAddress,
            userAgent,
            previousHash);

        // Compute the row hash
        auditLog.ComputeRowHash();

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    private async Task<string> GetLastRowHashAsync(CancellationToken cancellationToken)
    {
        var lastLog = await _auditLogRepository.GetLastAsync(cancellationToken);
        return lastLog?.RowHash ?? string.Empty;
    }
}