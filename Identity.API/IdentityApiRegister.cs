using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace Identity.API;

public static class IdentityApiRegister
{
    public static void AddIdentityInApiDependencies(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
       // services.AddFastEndpoints();
    }

    public static void UseIdentityInApiDependencies(this IApplicationBuilder app)
    {
        //app.UseFastEndpoints();
    }
}