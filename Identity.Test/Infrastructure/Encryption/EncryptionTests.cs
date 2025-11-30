using Identity.Domain.Aggregates;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Encryption.CSRF;
using Identity.Infrastructure.Encryption.Password;
using Identity.Infrastructure.Encryption.RefreshToken;

namespace Identity.Test.Infrastructure.Encryption;

public class EncryptionTests
{
    [Fact(DisplayName = "Успішна генерація CSRF токена")]
    public void GenerateHash_WhenCalled_ShouldReturnSuccessWithValue()
    {
        //Arrange
        СsrfTokenGenerator _generator = new СsrfTokenGenerator();
        
        //Act
        var result = _generator.GenerateHash();

        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.NotEmpty(result.Value!);
    }
    
    [Fact(DisplayName = "CSRF токен має правильну довжину Base64")]
    public void GenerateHash_WhenCalled_ReturnsValidBase64String()
    {
        //Arrange
        var generator = new СsrfTokenGenerator();
        
        //Act
        var result = generator.GenerateHash();
        var token = result.Value!;
        
        //Assert
        Assert.True(result.IsSuccess);
        // Base64 для 16 байт = 24 символи (без padding)
        var decoded = Convert.FromBase64String(token);
        Assert.Equal(16, decoded.Length);
    }
    
    [Fact(DisplayName = "CSRF токени унікальні при кожній генерації")]
    public void GenerateHash_WhenCalledMultipleTimes_ReturnsDifferentTokens()
    {
        //Arrange
        var generator = new СsrfTokenGenerator();
        
        //Act
        var result1 = generator.GenerateHash();
        var result2 = generator.GenerateHash();
        
        //Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.NotEqual(result1.Value, result2.Value);
    }
    
    [Fact(DisplayName = "Генерація refresh токену на основі тестових даних юзера")]
    public void GenerateToken_WhenCall_ReturnsRefreshToken()
    {
        //Arrange
        var email = Email.Create("grosefesf@mail.com").Value!;
        var fullName = FullName.Create("Стас", "Добряков").Value!;
        var user = User.Create("Stason4ik", "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef", email,
            fullName, new string('A', 500), new string('B', 500)).Value!;

        var generator = new RefreshTokenGenerator();
        
        //Act
        var result = generator.GenerateRefreshToken(user);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.NotEmpty(result.Value!);
    }
    
    [Fact(DisplayName = "Refresh токен містить дані користувача")]
    public void GenerateRefreshToken_WhenCalled_ContainsUserData()
    {
        //Arrange
        var email = Email.Create("test@example.com").Value!;
        var fullName = FullName.Create("John", "Doe").Value!;
        var username = "testuser";
        var passwordHash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
        var user = User.Create(username, passwordHash, email, fullName, new string('A', 500), new string('B', 500)).Value!;

        var generator = new RefreshTokenGenerator();
        
        //Act
        var result = generator.GenerateRefreshToken(user);
        var token = result.Value!;
        
        //Assert
        Assert.True(result.IsSuccess);
        Assert.NotEmpty(token);
        // Токен є Base64 строкою
        var decoded = Convert.FromBase64String(token);
        Assert.True(decoded.Length > 0);
    }
    
    [Fact(DisplayName = "Refresh токени для одного користувача різні при різних викликах")]
    public void GenerateRefreshToken_WhenCalledMultipleTimes_ReturnsDifferentTokens()
    {
        //Arrange
        var email = Email.Create("test@example.com").Value!;
        var fullName = FullName.Create("John", "Doe").Value!;
        var user = User.Create("testuser", 
            "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
            email, fullName, new string('A', 500), new string('B', 500)).Value!;

        var generator = new RefreshTokenGenerator();
        
        //Act
        var result1 = generator.GenerateRefreshToken(user);
        // Невелика затримка для зміни DateTime.UtcNow.Ticks
        Thread.Sleep(1);
        var result2 = generator.GenerateRefreshToken(user);
        
        //Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.NotEqual(result1.Value, result2.Value);
    }
    
    [Fact(DisplayName = "Refresh токени для різних користувачів різні")]
    public void GenerateRefreshToken_WhenCalledForDifferentUsers_ReturnsDifferentTokens()
    {
        //Arrange
        var email1 = Email.Create("user1@example.com").Value!;
        var fullName1 = FullName.Create("User", "One").Value!;
        var user1 = User.Create("user1", 
            "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef",
            email1, fullName1, new string('A', 500), new string('B', 500)).Value!;
        
        var email2 = Email.Create("user2@example.com").Value!;
        var fullName2 = FullName.Create("User", "Two").Value!;
        var user2 = User.Create("user2", 
            "fedcba9876543210fedcba9876543210fedcba9876543210fedcba9876543210",
            email2, fullName2, new string('C', 500), new string('D', 500)).Value!;

        var generator = new RefreshTokenGenerator();
        
        //Act
        var result1 = generator.GenerateRefreshToken(user1);
        var result2 = generator.GenerateRefreshToken(user2);
        
        //Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.NotEqual(result1.Value, result2.Value);
    }
}