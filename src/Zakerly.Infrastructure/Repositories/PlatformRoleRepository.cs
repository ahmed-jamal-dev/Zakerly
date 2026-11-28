using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Repositories;

public class PlatformRoleRepository : IPlatformRoleRepository
{
    private readonly ZakerlyDbContext _context;

    public PlatformRoleRepository(ZakerlyDbContext context)
    {
        _context = context;
    }

    public async Task<PlatformRole?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.PlatformRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(pr => pr.Id == id, cancellationToken);
    }

    public async Task<PlatformRole?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.PlatformRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(pr => pr.Name == name, cancellationToken);
    }

    public async Task<List<PlatformRole>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.PlatformRoles
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}