using Listably.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.Storage;

public class LocalStorageService : IStorageService
{
    private readonly string _basePath;
    private readonly ILogger<LocalStorageService> _logger;

    public LocalStorageService(ILogger<LocalStorageService> logger)
    {
        _logger = logger;
        _basePath = Path.Combine(Directory.GetCurrentDirectory(), "storage");
        Directory.CreateDirectory(_basePath);
        _logger.LogInformation("Local storage initialized at {BasePath}", _basePath);
    }

    public async Task<string> SaveAsync(string container, byte[] data, string fileName, CancellationToken ct = default)
    {
        var dir = Path.Combine(_basePath, container);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, fileName);
        _logger.LogTrace("Saving file to {Path}, size={Size} bytes", path, data.Length);
        await File.WriteAllBytesAsync(path, data, ct);
        _logger.LogDebug("File saved to {Path}", path);
        return Path.Combine(container, fileName);
    }

    public Task<byte[]> GetAsync(string container, string path, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_basePath, container, path);
        _logger.LogTrace("Reading file from {Path}", fullPath);
        return File.ReadAllBytesAsync(fullPath, ct);
    }

    public Task DeleteAsync(string container, string path, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_basePath, container, path);
        _logger.LogDebug("Deleting file {Path}", fullPath);
        File.Delete(fullPath);
        return Task.CompletedTask;
    }
}
