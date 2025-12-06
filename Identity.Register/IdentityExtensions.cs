using Identity.API;
using Identity.Application;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace Identity.Register;

public static class IdentityExtensions
{
    public static void AddIdentityAssemblyModule(this IHostApplicationBuilder builder)
    {
        builder.AddIdentityInfrastructureDependencies(); // Infrastructure layer
        builder.AddIdentityApplicationDependencies(); // Application layer (MediatR, FluentValidation)
        builder.AddIdentityInApiDependencies(); // API layer
    }

    public static void AddIdentityAssemblyModule(this WebApplication app)
    {
        app.UseIdentityInApiDependencies();
    }
}