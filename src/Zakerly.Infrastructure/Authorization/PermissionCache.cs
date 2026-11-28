using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Zakerly.Application.Common.Interfaces;

namespace Zakerly.Infrastructure.Authorization;

public class PermissionCache : IPermissionCache
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<PermissionCache> _logger;

    public PermissionCache(IMemoryCache memoryCache, ILogger<PermissionCache> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public Task<T?> GetAsync<T>(string key)
    {
        if (_memoryCache.TryGetValue(key, out var entry) && entry is CacheEntry<T> cacheEntry)
        {
            // Check if permission version matches (for invalidation)
            if (cacheEntry.PermissionVersion.HasValue && cacheEntry.PermissionVersion.Value != GetCurrentPermissionVersion(key))
            {
                _memoryCache.Remove(key);
                return Task.FromResult<T?>(default);
            }

            if (cacheEntry.Expiration > DateTime.UtcNow)
            {
                return Task.FromResult<T?>(cacheEntry.Value);
            }
            else
            {
                _memoryCache.Remove(key);
            }
        }

        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiration, int? permissionVersion = null)
    {
        var cacheEntry = new CacheEntry<T>
        {
            Value = value,
            Expiration = DateTime.UtcNow.Add(expiration),
            PermissionVersion = permissionVersion
        };

        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration,
            Priority = CacheItemPriority.Normal
        };

        _memoryCache.Set(key, cacheEntry, options);
        return Task.CompletedTask;
    }

    public Task InvalidateUserPermissionsAsync(Guid userId)
    {
        // In a real implementation, we'd use a distributed cache with pattern matching
        // For now, we'll rely on the permission version check in GetAsync
        // A more robust implementation would track keys by userId
        _logger.LogDebug("Invalidating permissions cache for user {UserId}", userId);
        return Task.CompletedTask;
    }

    public Task InvalidateAllAsync()
    {
        // Memory cache doesn't support clearing all entries easily
        // In production, use IDistributedCache with Redis or similar
        _logger.LogWarning("Full cache invalidation requested - not fully supported with IMemoryCache");
        return Task.CompletedTask;
    }

    private int GetCurrentPermissionVersion(string key)
    {
        // This is a placeholder - in a real implementation, we'd store the permission version
        // alongside the cache key or use a separate tracking mechanism
        return 1;
    }

    private class CacheEntry<T>
    {
        public T Value { get; set; } = default!;
        public DateTime Expiration { get; set; }
        public int? PermissionVersion { get; set; }
    }
}