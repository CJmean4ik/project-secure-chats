using Identity.Infrastructure;
using Microsoft.Extensions.Hosting;

namespace Identity.Register;

public static class IdentityExtensions
{
    public static void RegisterIdentityAssemblyModule(this IHostApplicationBuilder builder)
    {
        builder.AddIdentityInfrastructureDependencies();
    }
}