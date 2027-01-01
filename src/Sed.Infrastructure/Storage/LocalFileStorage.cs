using Sed.Application.Storage;

namespace Sed.Infrastructure.Storage;

public sealed class LocalFileStorage(string rootPath): IFileStorage
{
    private readonly string _rootPath = Path.GetFullPath(rootPath);

    private string PathFor(string storageKey)
    {
	ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);
	
	if(storageKey.Any(c => !char.IsAsciiLetterOrDigit(c)))
	{
	    throw new ArgumentException("Invalid key storage", nameof(storageKey));
	}
	return Path.Combine(_rootPath, storageKey);
    }

    public async Task SaveAsync(string storageKey, Stream content, CancellationToken ct = default)
    {
	ArgumentNullException.ThrowIfNull(content);
	ct.ThrowIfCancellationRequested();

	var path = PathFor(storageKey);
	
	Directory.CreateDirectory(_rootPath);
	
	var tempPath = Path.Combine(_rootPath, $"{Guid.NewGuid():N}.tmp");

	try
	{
	   await using (var file = new FileStream(tempPath, 
					FileMode.CreateNew, FileAccess.Write, 
					FileShare.None, bufferSize:81920, useAsync:true))
	   {
		await content.CopyToAsync(file, ct);
		await file.FlushAsync(ct);
	   }

	   ct.ThrowIfCancellationRequested();
	   File.Move(tempPath, path, overwrite:true);
	}
	finally
	{
	    File.Delete(tempPath);
	}
    }
    
    public Task<Stream> OpenReadAsync(string storageKey, CancellationToken ct = default)
    {
	ct.ThrowIfCancellationRequested();
	
	Stream stream = new FileStream(
	  PathFor(storageKey),
 	  FileMode.Open,
	  FileAccess.Read,
	  FileShare.Read | FileShare.Delete,
	  bufferSize : 81920,
	  useAsync:true);
	
	return Task.FromResult(stream);
    }
   
    public Task DeleteAsync(string storageKey, CancellationToken ct = default)
    {
	ct.ThrowIfCancellationRequested();

	File.Delete(PathFor(storageKey));
	return Task.CompletedTask;
    }
}
