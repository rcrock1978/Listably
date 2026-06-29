namespace Listably.Application.Common.Interfaces;

public interface IStorageService
{
    Task<string> SaveAsync(string container, byte[] data, string fileName, CancellationToken ct = default);
    Task<byte[]> GetAsync(string container, string path, CancellationToken ct = default);
    Task DeleteAsync(string container, string path, CancellationToken ct = default);
}
