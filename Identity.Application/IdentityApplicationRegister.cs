using FluentValidation;
using Identity.Application.Contracts;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using Identity.Application.Services;

namespace Identity.Application;

public static class IdentityApplicationRegister
{
    public static void AddIdentityApplicationDependencies(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var assembly = Assembly.GetExecutingAssembly();
        
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<CookieService>();
    }
    
    public static void UseIdentityInfrastructureDependencies(this WebApplication app)
    {
    }
}