using Chat.Register;
using Identity.Register;
using Shared.Hubs;

namespace WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddSignalR();
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AngularPolicy", policyBuilder =>
            {
                policyBuilder
                    .WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        builder.AddIdentityAssemblyModule();
        builder.AddChatAssemblyModule();
        
        var app = builder.Build();
        
        app.UseCors("AngularPolicy");
        
        app.UseIdentityAssemblyModule();
        app.MapHub<ChatHub>("/chathub");
        
        app.Run();
    }
}