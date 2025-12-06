using Identity.Domain.Aggregates;
using Identity.Infrastructure.Context;
using Identity.Infrastructure.Encryption.CSRF;
using Identity.Infrastructure.Encryption.Password;
using Identity.Infrastructure.Extensions;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.JWT;
using Identity.Infrastructure.Options;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.UoW;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Shared.UnitOfWork;

namespace Identity.Infrastructure;

public static class IdentityInfrastructureRegister
{
    public static void AddIdentityInfrastructureDependencies(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;
        
        services.Configure<GuardOptions>(configuration.GetSection("GuardOptions"));
        services.Configure<CookiesOptions>(configuration.GetSection("CookiesOptions"));
        services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
        
        services.AddScoped<UserGuard>();
        services.AddDbContext<IdentityDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddHttpContextAccessor();
        
        services.AddScoped<CookiesGuard>();
        services.AddScoped<IPaswordHasher, PasswordHasher>();
        services.AddScoped<IJwtProvider<User>, JwtProvider>();
        services.AddScoped<IСsrfTokenGenerator, СsrfTokenGenerator>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).ApplyJwtAuthenticationSetting(builder);
    }
    
    public static void UseIdentityInfrastructureDependencies(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    }
}