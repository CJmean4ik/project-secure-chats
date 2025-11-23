using Identity.API;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace Identity.Register;

public static class IdentityExtensions
{
    public static void AddIdentityAssemblyModule(this IHostApplicationBuilder builder)
    {
        builder.AddIdentityInfrastructureDependencies();
        builder.AddIdentityInApiDependencies();
    }

    public static void AddIdentityAssemblyModule(this WebApplication app)
    {
        app.UseIdentityInApiDependencies();
    }
}