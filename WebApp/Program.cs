using Identity.API;
using Identity.Register;

namespace WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.AddIdentityAssemblyModule();
        
        var app = builder.Build();

        app.MapGet("/", () => "Hello World!");
        
        app.UseIdentityInApiDependencies();
        
        app.Run();
    }
}