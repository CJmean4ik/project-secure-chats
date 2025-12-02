using System.ComponentModel.DataAnnotations;
using Identity.Domain.Aggregates;
using Identity.Domain.Specifications;
using Identity.Domain.Validations;
using Identity.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;
using Shared.Specifications;

namespace Identity.Domain.Entities;

public class RefreshToken : Entity
{
    [Required(ErrorMessage = "TokenHash обов'язковий")]
    [StringLength(128, MinimumLength = 32, ErrorMessage = "TokenHash повинен містити від 32 до 128 символів")]
    public string TokenHash   { get; private set; }
    
    [Required(ErrorMessage = "ExpiresAt обов'язковий")]
    [FutureDate]
    public DateTime ExpiresAt { get; private set; }
    [Required(ErrorMessage = "Fingerprint обов'язковий")]  public DeviceFingerprint Fingerprint { get; private set; }
    
    public Guid? RevokedByDeviceId  { get; private set; }
    public DateTime? RevokedAt     { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }
    
    public bool IsActive => !IsRevoked && !IsExpired;
    public bool IsRevoked => RevokedAt != null && RevokedByDeviceId != null;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    
    //Navigation properties
    public Guid UserId { get; private set; }
    
    public User User   { get; private set; }
    
    public static class Specs
    {
        public static Specification<RefreshToken> GetByIdSpecification(Guid id) => new ByIdSpecification<RefreshToken>(id);
        
        public static Specification<RefreshToken> GetIsActiveSpecification() => new ActiveRefreshTokenSpecification();
        
        public static Specification<RefreshToken> GetByHasSpecification(string hash) => new RefreshTokenByHashSpecification(hash);
    }
    
    //For EF
    protected  RefreshToken() {}
    
    protected  RefreshToken(string tokenHash, DeviceFingerprint fingerprint, DateTime expiresAt, DateTime? revokedAt, Guid? revokedByDeviceId, Guid? replacedByTokenId) : base()
    {
        TokenHash = tokenHash;
        Fingerprint = fingerprint;
        ExpiresAt = expiresAt;
        RevokedAt = revokedAt;
        RevokedByDeviceId = revokedByDeviceId;
        ReplacedByTokenId = replacedByTokenId;
    }
    
    public static Result<RefreshToken> Create(string tokenHash, DeviceFingerprint fingerprint, DateTime expiresAt)
    {
        var refreshToken = new RefreshToken(
            tokenHash,
            fingerprint,
            expiresAt,
            revokedAt: null,
            revokedByDeviceId: null,
            replacedByTokenId: null
        );

        var result = refreshToken.ValidateProperties();
        return result.IsSuccess ? Result<RefreshToken>.Success(refreshToken) : result.MapTo<RefreshToken>();
    }
    
    public Result Revoke(Guid revokedByDeviceId)
    {
        if(!IsActive) return Result.Failure(ErrorBuilder.CreateDomain("Неможливо провести revoke", "Токен вже не активний, ротація не можлива"));
        RevokedAt = DateTime.UtcNow;
        RevokedByDeviceId = revokedByDeviceId;
        
        return Result.Success();
    }
    
    public Result Rotate(Guid revokedByDeviceId, Guid newTokenId)
    {
        if (!IsActive) return Result.Failure(ErrorBuilder.CreateDomain("Ротація неможлива", "Токен неактивний" ));

        Revoke(revokedByDeviceId);
        ReplacedByTokenId = newTokenId;

        return Result.Success();
    }

    public Result CompareFingerprint(DeviceFingerprint fingerprint) => fingerprint == Fingerprint
        ? Result.Success()
        : Result.Failure(ErrorBuilder.CreateDomain("DeviceFingerprint не співпадають", "Ідентифікатори пристроїв не співпадають, аутентифікуйтесь ще раз"));
}