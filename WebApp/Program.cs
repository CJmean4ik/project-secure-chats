using Chat.Register;
using Identity.Register;

namespace WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.AddIdentityAssemblyModule();
        builder.AddChatAssemblyModule();
        
        var app = builder.Build();
        
        app.UseIdentityAssemblyModule();
        
        app.Run();
    }
}