using System.Security.Claims;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Encryption.CSRF;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;
using Shared.Errors;

namespace Identity.Test.Infrastructure.Guards;

public class UserGuardTests
{
    [Fact(DisplayName = "Отримання ідентифікатора поточного користувача при наявності claims")]
    public void GetCurrentUserId_WhenUserHasClaims_ReturnsSuccessWithUserId()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, "test@example.com"),
            new(ClaimTypes.Name, "testuser")
        };
        
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext
        {
            User = principal
        };
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions
        {
            DeviceIdName = "DeviceId"
        };
        var cookieOptions = new CookiesOptions
        {
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                CsrfTokenHours = 24
            }
        };
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.GetCurrentUserId();
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(userId, result.Value);
    }
    
    [Fact(DisplayName = "Отримання ідентифікатора поточного користувача при відсутності HttpContext повертає помилку")]
    public void GetCurrentUserId_WhenHttpContextIsNull_ReturnsFailure()
    {
        //Arrange
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions();
        var cookieOptions = new CookiesOptions();
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.GetCurrentUserId();
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Не вдалося отримати ідентифікатор поточного користувача", result.Error.Message);
    }
    
    [Fact(DisplayName = "Отримання ідентифікатора поточного користувача при відсутності claim повертає помилку")]
    public void GetCurrentUserId_WhenClaimIsMissing_ReturnsFailure()
    {
        //Arrange
        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, "test@example.com"),
            new(ClaimTypes.Name, "testuser")
        };
        
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext
        {
            User = principal
        };
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions();
        var cookieOptions = new CookiesOptions();
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.GetCurrentUserId();
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Не вдалося отримати ідентифікатор поточного користувача", result.Error.Message);
    }
    
    [Fact(DisplayName = "Отримання device fingerprint при наявності всіх необхідних даних")]
    public void GetCurrentUserDeviceFingerprint_WhenAllDataExists_ReturnsSuccess()
    {
        //Arrange
        var deviceId = Guid.NewGuid().ToString();
        var ipAddress = "192.168.1.1";
        var userAgent = "Mozilla/5.0 Test Browser";
        
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new("DeviceId", deviceId)
        };
        
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext
        {
            User = principal
        };
        httpContext.Connection.RemoteIpAddress = System.Net.IPAddress.Parse(ipAddress);
        httpContext.Request.Headers["User-Agent"] = userAgent;
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions
        {
            DeviceIdName = "DeviceId"
        };
        var cookieOptions = new CookiesOptions();
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.GetCurrentUserDeviceFingerprint();
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(deviceId, result.Value!.Fingerprint);
        Assert.Equal(ipAddress, result.Value.IpAddress);
        Assert.Equal(userAgent, result.Value.UserAgent);
    }
    
    [Fact(DisplayName = "Встановлення CSRF токена при наявності HttpContext")]
    public void SetCsrfToken_WhenHttpContextExists_ReturnsSuccess()
    {
        //Arrange
        var csrfToken = "test_csrf_token";
        var httpContext = new DefaultHttpContext();
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        csrfGeneratorMock.Setup(x => x.GenerateHash())
            .Returns(Shared.Result.Result<string>.Success(csrfToken));
        
        var guardOptions = new GuardOptions
        {
            CsrfTokenName = "X-CSRF-Token"
        };
        var cookieOptions = new CookiesOptions
        {
            SameSite = "Strict",
            Expires = new ExpirationOptions
            {
                CsrfTokenHours = 24
            }
        };
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.SetCsrfToken();
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.True(httpContext.Response.Headers.ContainsKey("Set-Cookie"));
        csrfGeneratorMock.Verify(x => x.GenerateHash(), Times.Once);
    }
    
    [Fact(DisplayName = "Валідація CSRF токена при співпадінні токенів")]
    public void ValidateCsrfToken_WhenTokensMatch_ReturnsSuccess()
    {
        //Arrange
        var csrfToken = "test_csrf_token";
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-CSRF-Token"] = csrfToken;
        httpContext.Request.Headers["Cookie"] = $"X-CSRF-Token={csrfToken}";
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions
        {
            CsrfTokenName = "X-CSRF-Token"
        };
        var cookieOptions = new CookiesOptions();
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.ValidateCsrfToken();
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
    }
    
    [Fact(DisplayName = "Валідація CSRF токена при неспівпадінні токенів повертає помилку")]
    public void ValidateCsrfToken_WhenTokensDoNotMatch_ReturnsFailure()
    {
        //Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-CSRF-Token"] = "token_from_header";
        httpContext.Request.Headers["Cookie"] = "X-CSRF-Token=token_from_cookie";
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions
        {
            CsrfTokenName = "X-CSRF-Token"
        };
        var cookieOptions = new CookiesOptions();
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.ValidateCsrfToken();
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("Валідація CSRF не пройшла", result.Error.Message);
    }
    
    [Fact(DisplayName = "Валідація CSRF токена при відсутності токена в заголовках повертає помилку")]
    public void ValidateCsrfToken_WhenTokenMissingInHeader_ReturnsFailure()
    {
        //Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["Cookie"] = "X-CSRF-Token=token_from_cookie";
        
        var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContext);
        
        var csrfGeneratorMock = new Mock<IСsrfTokenGenerator>();
        var guardOptions = new GuardOptions
        {
            CsrfTokenName = "X-CSRF-Token"
        };
        var cookieOptions = new CookiesOptions();
        
        var guardOptionsMock = new Mock<IOptions<GuardOptions>>();
        guardOptionsMock.Setup(x => x.Value).Returns(guardOptions);
        
        var cookieOptionsMock = new Mock<IOptions<CookiesOptions>>();
        cookieOptionsMock.Setup(x => x.Value).Returns(cookieOptions);
        
        var userGuard = new UserGuard(httpContextAccessorMock.Object, csrfGeneratorMock.Object, cookieOptionsMock.Object, guardOptionsMock.Object);
        
        //Act
        var result = userGuard.ValidateCsrfToken();
        
        //Assert
        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, result.Error!.Type);
        Assert.Contains("CSRF токен відсутній в запиті", result.Error.Message);
    }
}

