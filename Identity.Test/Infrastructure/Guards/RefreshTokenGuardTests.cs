using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using Shared.Errors;

namespace Identity.Test.Infrastructure.Guards;

public class RefreshTokenGuardTests
{
    [Fact(DisplayName = "Встановлення refresh токена в cookies при наявності HttpContext")]
    public void SetTokenInCookies_WhenHttpContextExists_ReturnsSuccess()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            RefreshTokenName = "refresh_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                RefreshTokenDays = 7
            }
        };
        
        var httpContext = new DefaultHttpContext();
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var refreshTokenGuard = new RefreshTokenGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        var token = "test_refresh_token";
        
        //Act
        var result = refreshTokenGuard.SetTokenInCookies(token);
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.True(httpContext.Response.Headers.ContainsKey("Set-Cookie"));
    }
    
    [Fact(DisplayName = "Отримання refresh токена з cookies при наявності токена")]
    public void GetTokenFromCookies_WhenTokenExists_ReturnsSuccessWithToken()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            RefreshTokenName = "refresh_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                RefreshTokenDays = 7
            }
        };
        
        var httpContext = new DefaultHttpContext();
        var expectedToken = "test_refresh_token";
        httpContext.Request.Headers["Cookie"] = $"{guardOptions.RefreshTokenName}={expectedToken}";
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var refreshTokenGuard = new RefreshTokenGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        
        //Act
        var result = refreshTokenGuard.GetTokenFromCookies();
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(expectedToken, result.Value);
    }
    
    [Fact(DisplayName = "Отримання refresh токена при відсутності токена повертає помилку")]
    public void GetTokenFromCookies_WhenTokenDoesNotExist_ReturnsFailure()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            RefreshTokenName = "refresh_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                RefreshTokenDays = 7
            }
        };
        
        var httpContext = new DefaultHttpContext();
        // Cookies пусті за замовчуванням
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var refreshTokenGuard = new RefreshTokenGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        
        //Act
        var result = refreshTokenGuard.GetTokenFromCookies();
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Не вдалося отримати токен", result.Error.Message);
    }
    
    [Fact(DisplayName = "Встановлення refresh токена при відсутності HttpContext повертає помилку")]
    public void SetTokenInCookies_WhenHttpContextIsNull_ReturnsFailure()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            RefreshTokenName = "refresh_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                RefreshTokenDays = 7
            }
        };
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var refreshTokenGuard = new RefreshTokenGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        var token = "test_refresh_token";
        
        //Act
        var result = refreshTokenGuard.SetTokenInCookies(token);
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Не вдалося встановити токен в Cookies", result.Error.Message);
    }
    
    [Fact(DisplayName = "Отримання refresh токена при відсутності HttpContext повертає помилку")]
    public void GetTokenFromCookies_WhenHttpContextIsNull_ReturnsFailure()
    {
        //Arrange
        var guardOptions = new GuardOptions
        {
            RefreshTokenName = "refresh_token"
        };
        
        var cookieOptions = new CookiesOptions
        {
            UseHttpOnly = true,
            Secure = true,
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                RefreshTokenDays = 7
            }
        };
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var refreshTokenGuard = new RefreshTokenGuard(httpContextAccessorMock.Object, guardOptionsMock.Object, cookieOptionsMock.Object);
        
        //Act
        var result = refreshTokenGuard.GetTokenFromCookies();
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Не вдалося отримати токен з Cookies", result.Error.Message);
    }
}

