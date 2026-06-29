using Listably.Application.Common.Interfaces;

namespace Listably.Infrastructure.Storage;

public class LocalStorageService : IStorageService
{
    private readonly string _basePath;

    public LocalStorageService()
    {
        _basePath = Path.Combine(Directory.GetCurrentDirectory(), "storage");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveAsync(string container, byte[] data, string fileName, CancellationToken ct = default)
    {
        var dir = Path.Combine(_basePath, container);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, fileName);
        await File.WriteAllBytesAsync(path, data, ct);
        return Path.Combine(container, fileName);
    }

    public Task<byte[]> GetAsync(string container, string path, CancellationToken ct = default)
        => File.ReadAllBytesAsync(Path.Combine(_basePath, container, path), ct);

    public Task DeleteAsync(string container, string path, CancellationToken ct = default)
    {
        File.Delete(Path.Combine(_basePath, container, path));
        return Task.CompletedTask;
    }
}
