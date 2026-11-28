using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Repositories;

public class RolePermissionRepository : IRolePermissionRepository
{
    private readonly ZakerlyDbContext _context;

    public RolePermissionRepository(ZakerlyDbContext context)
    {
        _context = context;
    }

    public async Task<List<RolePermission>> GetByPlatformRoleIdAsync(int platformRoleId, CancellationToken cancellationToken)
    {
        return await _context.RolePermissions
            .AsNoTracking()
            .Where(rp => rp.PlatformRoleId == platformRoleId)
            .ToListAsync(cancellationToken);
    }

    public async Task<RolePermission?> GetByPlatformRoleIdAndPermissionIdAsync(int platformRoleId, Guid permissionId, CancellationToken cancellationToken)
    {
        return await _context.RolePermissions
            .AsNoTracking()
            .FirstOrDefaultAsync(rp => rp.PlatformRoleId == platformRoleId && rp.PermissionId == permissionId, cancellationToken);
    }

    public async Task AddAsync(RolePermission rolePermission, CancellationToken cancellationToken)
    {
        await _context.RolePermissions.AddAsync(rolePermission, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(RolePermission rolePermission, CancellationToken cancellationToken)
    {
        _context.RolePermissions.Remove(rolePermission);
        await _context.SaveChangesAsync(cancellationToken);
    }
}