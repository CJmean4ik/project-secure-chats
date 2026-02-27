using Microsoft.Extensions.Options;
using Shared.Errors;
using Shared.Result;
using FileOptions = Chat.Infrastructure.Options.FileOptions;

namespace Chat.Infrastructure.Providers.FileProvider;

public class FileProvider : IFileProvider
{
    private readonly FileOptions _fileOptions;

    public FileProvider(IOptions<FileOptions> options)
    {
        _fileOptions = options.Value;
        
    }

    public string GetRelativePath(string fileName)
    {
        string relativePath = $"{fileName}.bin";
        if (_fileOptions.SplitByDate)
        {
            var currentDate = DateTime.UtcNow;
            string dateFolder = currentDate.ToString("yyyy-MM-dd/HH-mm-ss");
            relativePath = Path.Combine(dateFolder, relativePath);
        }
        return relativePath;
    }
    public async Task<Result<string>> SaveFileAsync(string fileName, byte[] fileContent)
    {
        return await SaveFileByByteAsync(fileName, fileContent);
    }
    public async Task<Result<string>> SaveFileAsync(string fileName, string fileContent)
    {
        var bytes = Convert.FromBase64String(fileContent);
        return await SaveFileByByteAsync(fileName, bytes);
    }

    public async Task<Result<byte[]>> GetFileContentAsync(string filePath)
    {
        string fullPath = Path.Combine(_fileOptions.FullPath, filePath);
        if (!File.Exists(fullPath)) return Result<byte[]>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося вивантажити файл", $"Файл за шляхом {filePath} не був знайдений"));
        
        var bytes = await File.ReadAllBytesAsync(fullPath);
        return Result<byte[]>.Success(bytes);
    }


    private async Task<Result<string>> SaveFileByByteAsync(string fileName, byte[] fileContent)
    {
        string fullPath;
        string relativePath = GetRelativePath(fileName);
        fullPath = Path.Combine(_fileOptions.FullPath, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await File.WriteAllBytesAsync(fullPath, fileContent);
        return Result<string>.Success(relativePath);
    }
}