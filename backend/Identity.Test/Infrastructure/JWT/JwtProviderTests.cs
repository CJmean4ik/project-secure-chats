using Identity.Domain.Aggregates;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.JWT;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Moq;

namespace Identity.Test.Infrastructure.JWT;

public class JwtProviderTests
{
    [Fact(DisplayName = "Генерація JWT токена для користувача")]
    public void GenerateAccessToken_WhenCalledWithValidUser_ReturnsSuccessWithToken()
    {
        //Arrange
        var jwtOptions = new JwtOptions
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            SecretKey = "ThisIsAVeryLongSecretKeyForTestingPurposes123456789",
            ExpiryInMinutes = 60
        };
        
        var guardOptions = new GuardOptions
        {
            DeviceIdName = "DeviceId"
        };
        
        var jwtOptionsMock = new Mock<IOptions<JwtOptions>>();
        jwtOptionsMock.Setup(x => x.Value).Returns(jwtOptions);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var email = Email.Create("test@example.com").Value!;
        var fullName = FullName.Create("John", "Doe").Value!;
        var user = User.Create("testuser", 
            "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
            email, fullName, new string('A', 500), new string('B', 500)).Value!;
        
        var jwtProvider = new JwtProvider(jwtOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = jwtProvider.GenerateAccessToken(user);
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.NotEmpty(result.Value!);
    }
    
    [Fact(DisplayName = "JWT токен містить правильні claims")]
    public void GenerateAccessToken_WhenCalled_ContainsCorrectClaims()
    {
        //Arrange
        var jwtOptions = new JwtOptions
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            SecretKey = "ThisIsAVeryLongSecretKeyForTestingPurposes123456789",
            ExpiryInMinutes = 60
        };
        
        var guardOptions = new GuardOptions
        {
            DeviceIdName = "DeviceId"
        };
        
        var jwtOptionsMock = new Mock<IOptions<JwtOptions>>();
        jwtOptionsMock.Setup(x => x.Value).Returns(jwtOptions);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var email = Email.Create("test@example.com").Value!;
        var fullName = FullName.Create("John", "Doe").Value!;
        var user = User.Create("testuser", 
            "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
            email, fullName, new string('A', 500), new string('B', 500)).Value!;
        
        var jwtProvider = new JwtProvider(jwtOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = jwtProvider.GenerateAccessToken(user);
        var token = result.Value!;
        
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(token);
        
        //Assert
        Assert.Equal(user.Id.ToString(), jsonToken.Claims.First(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier).Value);
        Assert.Equal(user.Email.Mail, jsonToken.Claims.First(c => c.Type == System.Security.Claims.ClaimTypes.Email).Value);
        Assert.Equal(user.Username, jsonToken.Claims.First(c => c.Type == System.Security.Claims.ClaimTypes.Name).Value);
        Assert.NotNull(jsonToken.Claims.FirstOrDefault(c => c.Type == guardOptions.DeviceIdName));
        Assert.Equal(jwtOptions.Issuer, jsonToken.Issuer);
        Assert.Equal(jwtOptions.Audience, jsonToken.Audiences.First());
    }
    
    [Fact(DisplayName = "JWT токен має правильний термін дії")]
    public void GenerateAccessToken_WhenCalled_HasCorrectExpiration()
    {
        //Arrange
        var expiryMinutes = 30;
        var jwtOptions = new JwtOptions
        {
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            SecretKey = "ThisIsAVeryLongSecretKeyForTestingPurposes123456789",
            ExpiryInMinutes = expiryMinutes
        };
        
        var guardOptions = new GuardOptions
        {
            DeviceIdName = "DeviceId"
        };
        
        var jwtOptionsMock = new Mock<IOptions<JwtOptions>>();
        jwtOptionsMock.Setup(x => x.Value).Returns(jwtOptions);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var email = Email.Create("test@example.com").Value!;
        var fullName = FullName.Create("John", "Doe").Value!;
        var user = User.Create("testuser", 
            "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
            email, fullName, new string('A', 500), new string('B', 500)).Value!;
        
        var jwtProvider = new JwtProvider(jwtOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var beforeGeneration = DateTime.UtcNow;
        var result = jwtProvider.GenerateAccessToken(user);
        var afterGeneration = DateTime.UtcNow;
        
        var token = result.Value!;
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jsonToken = handler.ReadJwtToken(token);
        
        //Assert
        Assert.True(jsonToken.ValidTo > beforeGeneration.AddMinutes(expiryMinutes).AddSeconds(-5));
        Assert.True(jsonToken.ValidTo < afterGeneration.AddMinutes(expiryMinutes).AddSeconds(5));
    }
}

