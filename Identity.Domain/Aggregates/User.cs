using System.ComponentModel.DataAnnotations;
using Identity.Domain.Entities;
using Identity.Domain.Specifications;
using Identity.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;
using Shared.Specifications;

namespace Identity.Domain.Aggregates;

public class User : Entity
{
    public const int MAX_LOGIN_ATTEMPTS = 5;
    public static readonly TimeSpan[] BLOCKED_STEPS =
    [
        TimeSpan.FromMinutes(5),
        TimeSpan.FromHours(1),
        TimeSpan.FromDays(1)
    ];
    private readonly List<RefreshToken> _refreshTokens = new List<RefreshToken>();
    
    [Required(ErrorMessage = "Username обов'язковий")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username повинен бути від 3 до 50 символів")]
    public string Username { get; private set; }

    [Required(ErrorMessage = "PasswordHash обов'язковий")]
    [StringLength(128, MinimumLength = 32, ErrorMessage = "PasswordHash повинен бути від 32 до 128 символів")]
    public string PasswordHash { get; private set; }

    [Required(ErrorMessage = "Публічний ключ шифрування обов'язковий")]
    [StringLength(500)]
    public string PublicKeyEncryption { get; private set; }

    [Required(ErrorMessage = "Публічний ключ підпису обов'язковий")]
    [StringLength(500)]
    public string PublicKeySigning { get; private set; }
    
    [Required] public FullName FullName { get; private set; }
    [Required] public Email Email { get; private set; }
    
    public int FailedLoginCount { get; private set; }

    public bool IsBlocked { get; private set; }

    public DateTime? BlockedUntil { get; private set; }
    
    public int BlockedCount { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
    
    public static class Specs
    {
        public static Specification<User> GetByIdSpecification(Guid id) => new ByIdSpecification<User>(id);
        
        public static Specification<User> GetUsernameSpecification(string username) => new UserByUsernameSpecification(username);
        
        public static Specification<User> GetByEmailSpecification(Email email) => new UserByEmailSpecification(email);
    }
    
    //For EF
    protected User() {}
    
    protected  User(string username, string passwordHash, Email email, FullName fullName, string publicKeyEncryption, string publicKeySigning) : base()
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        PublicKeyEncryption = publicKeyEncryption;
        PublicKeySigning = publicKeySigning;
        FullName = fullName;
    }   
    
    public static Result<User> Create(string username, string passwordHash, Email email, FullName fullName, string publicKeyEncryption, string publicKeySigning)
    { 
        var user = new User(username, passwordHash, email,fullName, publicKeyEncryption, publicKeySigning);
        var result = user.ValidateProperties();
        
        return result.IsSuccess ? Result<User>.Success(user) : result.MapTo<User>();
    }
    
    public Result CreateRefreshToken(string tokenHash, DeviceFingerprint fingerprint, DateTime expiresAt)
    {
        var refreshTokenResult = RefreshToken.Create(tokenHash, fingerprint, expiresAt);
        if(refreshTokenResult.IsFailure) return Result<User>.Failure(refreshTokenResult.Error);
        
        var refreshToken = refreshTokenResult.Value!;
        _refreshTokens.Add(refreshToken);
        
        return Result.Success();
    }
    
    public Result RevokeAllRefreshTokens(Guid deviceId)
    {
        var spec = RefreshToken.Specs.GetIsActiveSpecification();
        var allTokens = _refreshTokens.Where(spec.IsSatisfiedBy).ToList();
        foreach (var token in allTokens)
        {
            token.Revoke(deviceId);
        }
        return Result.Success();
    }
    
    public Result RevokeRefreshToken(Guid deviceId, string ip)
    {
        var spec = RefreshToken.Specs.GetByIdSpecification(deviceId);
        var refreshToken = _refreshTokens.FirstOrDefault(spec.IsSatisfiedBy);
        if (refreshToken == null) return Result.Failure(ErrorBuilder.CreateDomain($"Refresh token по ідентифікатору {deviceId} не знайдений",$"Не вдалося анулювати refreshToken у користувача {Username}"));

        var result = refreshToken.Revoke(deviceId);
        return result;
    }
    
    public Result RotateRefreshToken(Guid newTokenId, Guid deviceId)
    {
        var spec = RefreshToken.Specs.GetByIdSpecification(newTokenId);
        var refreshToken = _refreshTokens.FirstOrDefault(spec.IsSatisfiedBy);
        if (refreshToken == null) return Result.Failure(ErrorBuilder.CreateDomain($"Refresh token по ідентифікатору {newTokenId} не знайдений",$"Не вдалося оновити refreshToken у користувача {Username}"));

        var result = refreshToken.Rotate(deviceId, newTokenId);
        return result;
    }
    
    public Result ValidateCurrentRefreshToken(DeviceFingerprint fingerprint)
    {
        var spec = RefreshToken.Specs.GetIsActiveSpecification();
        var allActiveTokens = _refreshTokens.Where(spec.IsSatisfiedBy).ToList();
        var allActiveTokensCount = allActiveTokens.Count();
        if (allActiveTokensCount == 0)
        {
            RevokeAllRefreshTokens(fingerprint.Fingerprint);
            return Result.Failure(ErrorBuilder.CreateDomain("Валідація токену не пройшла", "Юзер не має активного токена"));
        }
        if (allActiveTokensCount > 1)
        {
            RevokeAllRefreshTokens(fingerprint.Fingerprint);
            return Result.Failure(ErrorBuilder.CreateDomain("Валідація токену не пройшла", "Юзер має два активних токена"));
        }

        var token = allActiveTokens[0];
        if (token.IsExpired)
        {
            RevokeRefreshToken(token.Id, fingerprint.IpAddress);
            return Result.Failure(ErrorBuilder.CreateDomain($"Refresh token {token.Id} минув", $"Токен користувача {Username} анульований"));
        }

        var result = token.CompareFingerprint(fingerprint);
        if (result.IsFailure)
        {
            RevokeRefreshToken(token.Id, fingerprint.IpAddress);
            return result;
        }
        
        if (HasOneActiveRefreshTokenForFingerprint(fingerprint) == false)
        {
            RevokeAllRefreshTokens(fingerprint.Fingerprint);
            return Result.Failure(ErrorBuilder.CreateDomain($"Валідація токену не пройшла", $"Декілька активних токенів для користувача {Username}"));
        }
        
        return Result.Success();
    }
    
    public bool HasOneActiveRefreshTokenForFingerprint(DeviceFingerprint fingerprint) => _refreshTokens.Count(rt => rt.IsActive && rt.Fingerprint.Equals(fingerprint)) == 1;

    public Result IncreaseFailureCount()
    {
        FailedLoginCount += 1;

        if (FailedLoginCount == MAX_LOGIN_ATTEMPTS)
        {
            IsBlocked = true;
            FailedLoginCount = 0;
            BlockedCount = Math.Min(BlockedCount + 1, BLOCKED_STEPS.Length);
            BlockedUntil = DateTime.UtcNow.Add(BLOCKED_STEPS[BlockedCount - 1]);
            
            return Result.Failure(ErrorBuilder.CreateApplication("Акаунт заблоковано",$"Ваш аканут було заблоковано до {BlockedUntil.Value:dd.MM.yyyy HH:mm} через перевищення спроб ведення правильного паролю" ));
        }
        
        return Result.Success();
    }

    public void SuccessLogin()
    {
        IsBlocked = false;
        FailedLoginCount = 0;
        BlockedUntil = DateTime.UtcNow;
        BlockedCount = Math.Max(0, BlockedCount - 1);
    }
    
}