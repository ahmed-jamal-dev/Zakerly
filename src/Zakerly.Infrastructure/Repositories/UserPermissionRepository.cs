using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Repositories;

public class UserPermissionRepository : IUserPermissionRepository
{
    private readonly ZakerlyDbContext _context;

    public UserPermissionRepository(ZakerlyDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserPermission>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _context.UserPermissions
            .AsNoTracking()
            .Include(up => up.Permission)
            .Where(up => up.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserPermission?> GetByUserIdAndPermissionIdAsync(Guid userId, Guid permissionId, Guid? courseId, CancellationToken cancellationToken)
    {
        return await _context.UserPermissions
            .AsNoTracking()
            .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId && up.CourseId == courseId, cancellationToken);
    }

    public async Task AddAsync(UserPermission userPermission, CancellationToken cancellationToken)
    {
        await _context.UserPermissions.AddAsync(userPermission, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(UserPermission userPermission, CancellationToken cancellationToken)
    {
        _context.UserPermissions.Remove(userPermission);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteExpiredAsync(CancellationToken cancellationToken)
    {
        var expiredPermissions = await _context.UserPermissions
            .Where(up => up.ExpiresAt.HasValue && up.ExpiresAt.Value < DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        if (expiredPermissions.Count > 0)
        {
            _context.UserPermissions.RemoveRange(expiredPermissions);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}