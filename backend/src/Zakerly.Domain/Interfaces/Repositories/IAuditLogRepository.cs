using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Domain.Interfaces.Repositories;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog auditLog, CancellationToken cancellationToken);
    Task<List<AuditLog>> GetByActorUserIdAsync(Guid actorUserId, int page, int pageSize, CancellationToken cancellationToken);
    Task<List<AuditLog>> GetByTargetUserIdAsync(Guid targetUserId, int page, int pageSize, CancellationToken cancellationToken);
    Task<List<AuditLog>> GetByActionAsync(string action, int page, int pageSize, CancellationToken cancellationToken);
    Task<List<AuditLog>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<AuditLog?> GetLastAsync(CancellationToken cancellationToken);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken);
    Task<List<AuditLog>> GetFilteredAsync(
        Guid? actorUserId,
        Guid? targetUserId,
        string? action,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<int> GetFilteredCountAsync(
        Guid? actorUserId,
        Guid? targetUserId,
        string? action,
        CancellationToken cancellationToken);
}