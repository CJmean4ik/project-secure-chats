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
        
        builder.AddIdentityAssemblyModule();
        builder.AddChatAssemblyModule();
        
        var app = builder.Build();
        
        app.UseIdentityAssemblyModule();
        app.MapHub<ChatHub>("/chathub");
        
        app.Run();
    }
}