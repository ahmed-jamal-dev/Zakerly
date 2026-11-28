using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Domain.Interfaces.Repositories;

public interface IPlatformRoleRepository
{
    Task<PlatformRole?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PlatformRole?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<List<PlatformRole>> GetAllAsync(CancellationToken cancellationToken);
}