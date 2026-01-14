using Chat.API.Endpoints;
using Chat.Application.Queries.GetChat;
using Chat.Infrastructure.Context;
using Chat.Infrastructure.Interceptors;
using Chat.Infrastructure.Repositories.Chat;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Chat.Register;

public static class ChatExtensions
{
    public static void AddChatAssemblyModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;

        services.AddScoped<ChatAuditInterceptor>();
        services.AddScoped<IChatRepository, ChatRepository>();
        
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
        //services.AddValidatorsFromAssembly(typeof(CookieService).Assembly);
    }
}