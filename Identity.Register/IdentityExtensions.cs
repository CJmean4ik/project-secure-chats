#region Usings
    using FastEndpoints;
    using FluentValidation;
    using Identity.API.Endpoints;
    using Identity.Application.Contracts;
    using Identity.Application.Services;
    using Identity.Domain.Aggregates;
    using Identity.Infrastructure.Context;
    using Identity.Infrastructure.Encryption.CSRF;
    using Identity.Infrastructure.Encryption.Password;
    using Identity.Infrastructure.Extensions;
    using Identity.Infrastructure.Guards;
    using Identity.Infrastructure.Interceptors;
    using Identity.Infrastructure.JWT;
    using Identity.Infrastructure.Options;
    using Identity.Infrastructure.Repositories;
    using Identity.Infrastructure.UnitOfWork;
    using Identity.Infrastructure.UoW;
    using MediatR;
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Shared.Behaviors;
    using Shared.Middlewares;
    using Shared.UnitOfWork;
#endregion

namespace Identity.Register;

public static class IdentityExtensions
{
    public static void AddIdentityAssemblyModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;
        
        services.Configure<GuardOptions>(configuration.GetSection("GuardOptions"));
        services.Configure<CookiesOptions>(configuration.GetSection("CookiesOptions"));
        services.Configure<JwtOptions>(configuration.GetSection("JwtOptions"));
        
        services.AddFastEndpoints(options =>
        {
            options.Assemblies = new[]
            {
                typeof(LoginEndpoint).Assembly
            };
        });
        
        services.AddHttpContextAccessor();
        
        services.AddDbContext<IdentityDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).ApplyJwtAuthenticationSetting(builder);
        services.AddAuthorization();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CookieService).Assembly);
        });
        services.AddValidatorsFromAssembly(typeof(CookieService).Assembly);
        
        services.AddScoped<UserGuard>();
        services.AddScoped<CookieService>();
        services.AddScoped<CookiesGuard>();
        services.AddScoped<IPaswordHasher, PasswordHasher>();
        services.AddScoped<IJwtProvider<User>, JwtProvider>();
        services.AddScoped<IСsrfTokenGenerator, СsrfTokenGenerator>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IdentityAuditInterceptor>();
        services.AddScoped<IUserGuardContext, UserGuardContextService>();
        
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
    }

    public static void UseIdentityAssemblyModule(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        
        app.UseMiddleware<GlobalExceptionHandler>();
        
        app.UseFastEndpoints();
    }
}