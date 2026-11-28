namespace Zakerly.Application.Common.Interfaces;

public interface IPermissionCache
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan expiration, int? permissionVersion = null);
    Task InvalidateUserPermissionsAsync(Guid userId);
    Task InvalidateAllAsync();
}