using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Domain.Interfaces.Repositories;

public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Permission?> GetByKeyAsync(string key, CancellationToken cancellationToken);
    Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken);
    Task<List<Permission>> GetByDomainAsync(string domain, CancellationToken cancellationToken);
}