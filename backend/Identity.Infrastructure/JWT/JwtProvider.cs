using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Identity.Domain.Aggregates;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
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
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        var credentials  = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email.Mail),
            new(ClaimTypes.Name, user.Username),
        };

        var expiration = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryInMinutes);
        var jwtSecurityToken = new JwtSecurityToken(audience: _jwtOptions.Audience, issuer: _jwtOptions.Issuer, expires: expiration, claims: claims, signingCredentials: credentials);
        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(jwtSecurityToken);
        return Result<string>.Success(token);
    }
    
    public Result<string> GenerateRefreshToken(User user)
    {
        var salt = new byte[32];
        using var randomGenerator = RandomNumberGenerator.Create();
        randomGenerator.GetBytes(salt);
        
        string data = $"{user.Username}|{user.PasswordHash}|{user.Email.Mail}|{DateTime.UtcNow.Ticks}|{Convert.ToBase64String(salt)}";
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(data);
        var hash = sha256.ComputeHash(bytes);
        var token = Convert.ToBase64String(hash);
        return Result<string>.Success(token);
    }
}