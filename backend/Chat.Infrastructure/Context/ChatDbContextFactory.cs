using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Chat.Infrastructure.Context;

/// <summary>
/// Only using for ef migrations
/// </summary>
public class ChatDbContextFactory : IDesignTimeDbContextFactory<ChatDbContext>
{
    public ChatDbContext CreateDbContext(string[] args)
    {
        var currentPath = Directory.GetCurrentDirectory();

        var possiblePaths = new[]
        {
            Path.Combine(currentPath, "..", "WebApp"),
            Path.Combine(currentPath, "..", "..", "WebApp"),
            currentPath
        };
        
        var configurationBuilder = new ConfigurationBuilder();
        string? basePath = null;
        
        foreach (var path in possiblePaths)
        {
            var appsettingsDevJson = Path.Combine(path, "appsettings.Development.json");
            var appsettingsJson = Path.Combine(path, "appsettings.json");
            
            if (File.Exists(appsettingsDevJson) || File.Exists(appsettingsJson))
            {
                basePath = path;
                configurationBuilder.SetBasePath(path);
                
                if (File.Exists(appsettingsJson))
                {
                    configurationBuilder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                }
                
                if (File.Exists(appsettingsDevJson))
                {
                    configurationBuilder.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
                }
                
                break;
            }
        }
        
        configurationBuilder.AddEnvironmentVariables();
        var configuration = configurationBuilder.Build();
        
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                $"Could not find connection string 'DefaultConnection'. " +
                $"Searched in paths: {string.Join(", ", possiblePaths)}. " +
                $"Please ensure it is configured in appsettings.json or appsettings.Development.json");
        }
        
        var optionsBuilder = new DbContextOptionsBuilder<ChatDbContext>();
        optionsBuilder.UseSqlServer(connectionString);
        
        return new ChatDbContext(null, optionsBuilder.Options);
    }
}