using System.Text;
using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Extensions;

public static class JwtExtensions
{
    public static AuthenticationBuilder ApplyJwtAuthenticationSetting(this AuthenticationBuilder authenticationBuilder, IHostApplicationBuilder hostApplicationBuilder)
    {
        authenticationBuilder.AddJwtBearer(options =>
        {
            var jwtOptions = hostApplicationBuilder.Configuration.GetSection("JwtOptions").Get<JwtOptions>(); 
            var guardOptions = hostApplicationBuilder.Configuration.GetSection("GuardOptions").Get<GuardOptions>(); 
            if (jwtOptions == null || guardOptions == null) throw new InvalidOperationException("JWT settings are not configured");

            options.Events = new JwtBearerEvents
            {   
                OnMessageReceived = context =>
                {
                    var token = context.Request.Cookies[guardOptions.JwtCookieName];
                    if(!string.IsNullOrWhiteSpace(token)) context.Token = token;
                    else
                    {
                        if (context.Request.Headers.ContainsKey("Authorization"))
                        {
                            var authHeader = context.Request.Headers["Authorization"].ToString();
                            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                            {
                                context.Token = authHeader.Substring("Bearer ".Length).Trim();
                            }
                        }
                    }
                    
                    return Task.CompletedTask;
                },
            };
            
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                ClockSkew = TimeSpan.Zero,
                RequireExpirationTime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
            };
        });
        return authenticationBuilder;
    }
}