using Identity.Infrastructure.Context;
using Identity.Infrastructure.Encryption.CSRF;
using Identity.Infrastructure.Encryption.Password;
using Identity.Infrastructure.Encryption.RefreshToken;
using Identity.Infrastructure.Extensions;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Options;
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
        
        services.AddDbContext<IdentityDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddHttpContextAccessor();
        
        services.AddScoped<UserGuard>();
        services.AddScoped<IPaswordHasher, PasswordHasher>();
        services.AddScoped<IСsrfTokenGenerator, СsrfTokenGenerator>();
        services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddScoped<IUnitOfWork, IUnitOfWork>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).ApplyJwtAuthenticationSetting(builder);
    }
    
    public static void UseIdentityInfrastructureDependencies(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    }
}