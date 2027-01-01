namespace Sed.Application.Storage;

public interface IFileStorage
{
    Task SaveAsync(string storageKey, Stream content, CancellationToken ct = default);
    Task<Stream> OpenReadAsync(string storageKey, CancellationToken ct = default);
    Task DeleteAsync(string storageKey, CancellationToken ct = default);
}
