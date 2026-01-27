using Shared.Result;

namespace Chat.Infrastructure.Providers.FileProvider;

public interface IFileProvider
{
    string GetRelativePath(string fileName);
    Task<Result<string>> SaveFileAsync(string fileName, byte[] fileContent);
    Task<Result<string>> SaveFileAsync(string fileName, string fileContent);
    Task<Result<byte[]>> GetFileContentAsync(string filePath);
}