using System.Collections.Concurrent;
using Serilog;

namespace Listably.WebApi.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly ConcurrentDictionary<string, RateLimitEntry> _clients = new();
    private const int MaxRequests = 100;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public RateLimitingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var entry = _clients.GetOrAdd(key, _ => new RateLimitEntry());
        lock (entry)
        {
            if (DateTime.UtcNow - entry.WindowStart > Window)
            {
                entry.WindowStart = DateTime.UtcNow;
                entry.Count = 0;
            }
            entry.Count++;
            if (entry.Count > MaxRequests)
            {
                Log.Warning("Rate limit exceeded for client {ClientIP} on {Path}", key, context.Request.Path);
                context.Response.StatusCode = 429;
                context.Response.Headers["Retry-After"] = "60";
                return;
            }
        }
        await _next(context);
    }

    private class RateLimitEntry
    {
        public DateTime WindowStart { get; set; } = DateTime.UtcNow;
        public int Count { get; set; }
    }
}
