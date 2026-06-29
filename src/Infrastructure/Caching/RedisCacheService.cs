using System.Text.Json;
using Listably.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisCacheService> _logger;

    public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        _logger.LogTrace("Cache GET {Key}", key);
        var data = await _cache.GetStringAsync(key, ct);
        if (data is null)
        {
            _logger.LogTrace("Cache MISS {Key}", key);
            return null;
        }
        _logger.LogTrace("Cache HIT {Key}", key);
        return JsonSerializer.Deserialize<T>(data);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default) where T : class
    {
        _logger.LogTrace("Cache SET {Key}, expiry={Expiry}", key, expiry?.ToString() ?? "none");
        var options = new DistributedCacheEntryOptions();
        if (expiry.HasValue) options.AbsoluteExpirationRelativeToNow = expiry;
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(value), options, ct);
        _logger.LogDebug("Cache SET {Key} completed", key);
    }
}
