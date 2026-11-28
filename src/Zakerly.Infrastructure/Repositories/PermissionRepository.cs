using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly ZakerlyDbContext _context;

    public PermissionRepository(ZakerlyDbContext context)
    {
        _context = context;
    }

    public async Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Permission?> GetByKeyAsync(string key, CancellationToken cancellationToken)
    {
        return await _context.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Key == key, cancellationToken);
    }

    public async Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Permissions
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Permission>> GetByDomainAsync(string domain, CancellationToken cancellationToken)
    {
        return await _context.Permissions
            .AsNoTracking()
            .Where(p => p.Domain == domain)
            .ToListAsync(cancellationToken);
    }
}