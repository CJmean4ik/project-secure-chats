using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using Shared.Errors;

namespace Identity.Test.Infrastructure.Guards;

public class JwtGuardTests
{
    [Fact(DisplayName = "Встановлення JWT токена в cookies при наявності HttpContext")]
    public void SetTokenInCookies_WhenHttpContextExists_ReturnsSuccess()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            JwtCookieName = "jwt_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                JwtMinutes = 60
            }
        };
        
        var httpContext = new DefaultHttpContext();
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var jwtGuard = new JwtGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        var token = "test_jwt_token";
        
        //Act
        var result = jwtGuard.SetTokenInCookies(token);
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.True(httpContext.Response.Headers.ContainsKey("Set-Cookie"));
    }
    
    [Fact(DisplayName = "Встановлення JWT токена в cookies з правильними параметрами")]
    public void SetTokenInCookies_WhenCalled_SetsCookieWithCorrectOptions()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            JwtCookieName = "jwt_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Lax",
            Expires = new ExpirationOptions
            {
                JwtMinutes = 120
            }
        };
        
        var httpContext = new DefaultHttpContext();
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var jwtGuard = new JwtGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        var token = "test_jwt_token";
        
        //Act
        var result = jwtGuard.SetTokenInCookies(token);
        
        //Assert
        Assert.True(result.IsSuccess);
        var cookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        Assert.Contains(guardOptions.JwtCookieName, cookieHeader);
        Assert.Contains("httponly", cookieHeader);
        Assert.Contains("secure", cookieHeader);
    }
    
    [Fact(DisplayName = "Встановлення JWT токена при відсутності HttpContext повертає помилку")]
    public void SetTokenInCookies_WhenHttpContextIsNull_ReturnsFailure()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            JwtCookieName = "jwt_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                JwtMinutes = 60
            }
        };
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var jwtGuard = new JwtGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        var token = "test_jwt_token";
        
        //Act
        var result = jwtGuard.SetTokenInCookies(token);
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Не вдалося встановити токен в Cookies", result.Error.Message);
    }
}

