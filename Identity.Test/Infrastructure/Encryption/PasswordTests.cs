using Identity.Infrastructure.Encryption.Password;
using Microsoft.AspNetCore.Identity;
using Shared.Errors;

namespace Identity.Test.Infrastructure.Encryption;

public class PasswordTests
{
    [Theory(DisplayName = "Генерація хешу пароля")]
    [InlineData("1qaz2wsx3edc")]
    public void GeneratePasswordHash_WhenCall_ReturnsPasswordHash(string password)
    {
        //Arrange
        var generator = new PasswordHasher();
        
        //Act
        var result = generator.HashPassword(password);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.NotEmpty(result.Value!);
    }
    
    [Theory(DisplayName = "Перевірка парою. Пароль співпадає")]
    [InlineData("1qaz2wsx3edc")]
    public void ValidationPasswordHash_WhenCalledWithSamePassword_ReturnSuccessResult(string password)
    {
        //Arrange
        var generator = new PasswordHasher();
        
        //Act
        var result = generator.HashPassword(password);
        var has = result.Value!;

        var validationResult = generator.DoesPasswordMath(password, has);

        //Assert
        Assert.True(validationResult.IsSuccess);
        Assert.False(validationResult.IsFailure);
    }
    
    [Theory(DisplayName = "Перевірка парою. Пароль не співпадає")]
    [InlineData("1qaz2wsx3edc")]
    public void ValidationPasswordHash_WhenCalledWithChangedOriginalPassword_ReturnDoesntMathResult(string password)
    {
        //Arrange
        var generator = new PasswordHasher();
        
        //Act
        var result = generator.HashPassword(password + "124124");
        var hash = result.Value!;

        var validationResult = generator.DoesPasswordMath(password, hash);

        //Assert
        Assert.True(validationResult.IsFailure);
        Assert.False(validationResult.IsSuccess);
        Assert.Equal(ErrorType.Infrastructure, validationResult.Error!.Type);
        Assert.Equal("Пароль не пройшов верифікацію", validationResult.Error!.Message);
        Assert.Equal("Паролі не співпадають!", validationResult.Error!.Detail);
    }
}