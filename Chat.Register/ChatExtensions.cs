using Chat.API.Endpoints;
using Chat.API.Endpoints.Chats;
using Chat.Application.Queries.GetChat;
using Chat.Infrastructure.Context;
using Chat.Infrastructure.Interceptors;
using Chat.Infrastructure.Notifications;
using Chat.Infrastructure.Providers.FileProvider;
using Chat.Infrastructure.Repositories.Chat;
using Chat.Infrastructure.Repositories.Message;
using Chat.Infrastructure.UnitOfWork;
using FastEndpoints;
using Identity.Infrastructure.UoW;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.UnitOfWork;
using FileOptions = Chat.Infrastructure.Options.FileOptions;

namespace Chat.Register;

public static class ChatExtensions
{
    public static void AddChatAssemblyModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        services.Configure<FileOptions>(configuration.GetSection("FileOptions"));
        
        services.AddScoped<ChatAuditInterceptor>();
        services.AddDbContext<ChatDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddFastEndpoints(options =>
        {
            options.Assemblies = new[]
            {
                typeof(GetChatEndpoint).Assembly
            };
        });
        
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(GetChatQuery).Assembly);
        });
        
        services.AddScoped<IChatUnitOfWork, ChatUnitOfWork>();
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<INotifier, ChatNotifier>();
        services.AddScoped<IFileProvider, FileProvider>();
        
        //services.AddValidatorsFromAssembly(typeof(CookieService).Assembly);
    }
}