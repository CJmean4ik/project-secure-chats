using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Identity.Domain.Aggregates;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Shared.Result;

namespace Identity.Infrastructure.JWT;

public class JwtProvider : IJwtProvider<User>
{
    private readonly JwtOptions _jwtOptions;
    private readonly GuardOptions _guardOptions;

    public JwtProvider(IOptions<JwtOptions> jwtOptions, IOptions<GuardOptions> guardOptions)
    {
        _guardOptions = guardOptions.Value;
        _jwtOptions = jwtOptions.Value;
    }

    public Result<string> GenerateAccessToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email.Mail),
            new(ClaimTypes.Name, user.Username),
            new(_guardOptions.DeviceIdName, Guid.NewGuid().ToString())
        };

        var expiration = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryInMinutes);
        var jwtSecurityToken = new JwtSecurityToken(audience: _jwtOptions.Audience, issuer: _jwtOptions.Issuer, expires: expiration, claims: claims);
        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(jwtSecurityToken);
        return Result<string>.Success(token);
    }
}