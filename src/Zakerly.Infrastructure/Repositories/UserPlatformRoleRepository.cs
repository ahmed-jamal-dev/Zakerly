using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Infrastructure.Persistence;

namespace Zakerly.Infrastructure.Repositories;

public class UserPlatformRoleRepository : IUserPlatformRoleRepository
{
    private readonly ZakerlyDbContext _context;

    public UserPlatformRoleRepository(ZakerlyDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserPlatformRole>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _context.UserPlatformRoles
            .AsNoTracking()
            .Where(upr => upr.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserPlatformRole?> GetByUserIdAndRoleIdAsync(Guid userId, int platformRoleId, CancellationToken cancellationToken)
    {
        return await _context.UserPlatformRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(upr => upr.UserId == userId && upr.PlatformRoleId == platformRoleId, cancellationToken);
    }

    public async Task<List<Guid>> GetUserIdsByRoleIdAsync(int platformRoleId, CancellationToken cancellationToken)
    {
        return await _context.UserPlatformRoles
            .AsNoTracking()
            .Where(upr => upr.PlatformRoleId == platformRoleId)
            .Select(upr => upr.UserId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(UserPlatformRole userPlatformRole, CancellationToken cancellationToken)
    {
        await _context.UserPlatformRoles.AddAsync(userPlatformRole, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(UserPlatformRole userPlatformRole, CancellationToken cancellationToken)
    {
        _context.UserPlatformRoles.Remove(userPlatformRole);
        await _context.SaveChangesAsync(cancellationToken);
    }
}