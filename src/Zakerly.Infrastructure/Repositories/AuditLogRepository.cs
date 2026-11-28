using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ZakerlyDbContext _context;

    public AuditLogRepository(ZakerlyDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog auditLog, CancellationToken cancellationToken)
    {
        await _context.AuditLogs.AddAsync(auditLog, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetByActorUserIdAsync(Guid actorUserId, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.ActorUserId == actorUserId)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetByTargetUserIdAsync(Guid targetUserId, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.TargetUserId == targetUserId)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetByActionAsync(string action, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.Action == action)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<AuditLog?> GetLastAsync(CancellationToken cancellationToken)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .CountAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetFilteredAsync(
        Guid? actorUserId,
        Guid? targetUserId,
        string? action,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs.AsNoTracking();

        if (actorUserId.HasValue)
            query = query.Where(a => a.ActorUserId == actorUserId.Value);

        if (targetUserId.HasValue)
            query = query.Where(a => a.TargetUserId == targetUserId.Value);

        if (!string.IsNullOrEmpty(action))
            query = query.Where(a => a.Action == action);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetFilteredCountAsync(
        Guid? actorUserId,
        Guid? targetUserId,
        string? action,
        CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs.AsNoTracking();

        if (actorUserId.HasValue)
            query = query.Where(a => a.ActorUserId == actorUserId.Value);

        if (targetUserId.HasValue)
            query = query.Where(a => a.TargetUserId == targetUserId.Value);

        if (!string.IsNullOrEmpty(action))
            query = query.Where(a => a.Action == action);

        return await query.CountAsync(cancellationToken);
    }
}