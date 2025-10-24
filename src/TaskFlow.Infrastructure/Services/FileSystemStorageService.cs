using Microsoft.Extensions.Configuration;
using TaskFlow.Application.Abstractions.Services;

namespace TaskFlow.Infrastructure.Services;

public class FileSystemStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public FileSystemStorageService(IConfiguration configuration)
    {
        var configuredPath = configuration["Storage:RootPath"];
        _rootPath = string.IsNullOrWhiteSpace(configuredPath)
            ? Path.Combine(AppContext.BaseDirectory, "uploads")
            : configuredPath;

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        var safeFileName = GetSafeFileName(fileName);
        var filePath = Path.Combine(_rootPath, safeFileName);

        await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fileStream, cancellationToken);

        return filePath;
    }

    public Task<Stream> GetAsync(string path, CancellationToken cancellationToken = default)
    {
        Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }

    private static string GetSafeFileName(string fileName)
    {
        var name = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        return $"{name}_{timestamp}{extension}";
    }
}
