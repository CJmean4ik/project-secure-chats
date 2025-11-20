using Identity.Domain.Aggregates;
using Identity.Domain.Specifications;
using Identity.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Result;
using Shared.Specifications;

namespace Identity.Domain.Entities;

public class RefreshToken : Entity
{
    public string TokenHash              { get; private set; }
    public DeviceFingerprint Fingerprint { get; private set; }
    public DateTime ExpiresAt            { get; private set; }
    public DateTime? RevokedAt           { get; private set; }
    public string? RevokedByIp           { get; private set; }
    public Guid? ReplacedByTokenId       { get; private set; }
    
    public bool IsActive => !IsRevoked && !IsExpired;
    public bool IsRevoked => RevokedAt != null;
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
    
    //Fo EF
    public RefreshToken() {}
    
    private RefreshToken(string tokenHash, DeviceFingerprint fingerprint, DateTime expiresAt, DateTime? revokedAt, string? revokedByIp, Guid? replacedByTokenId) : base()
    {
        TokenHash = tokenHash;
        Fingerprint = fingerprint;
        ExpiresAt = expiresAt;
        RevokedAt = revokedAt;
        RevokedByIp = revokedByIp;
        ReplacedByTokenId = replacedByTokenId;
    }
    
    public static Result<RefreshToken> Create(string tokenHash, DeviceFingerprint fingerprint, DateTime expiresAt)
    {
        //TODO: add validation
        var refreshToken = new RefreshToken(
            tokenHash,
            fingerprint,
            expiresAt,
            revokedAt: null,
            revokedByIp: null,
            replacedByTokenId: null
        );
        
        return Result<RefreshToken>.Success(refreshToken);
    }
    
    public Result Revoke(string revokedByIp)
    {
        if(!IsActive) return Result.Failure(ErrorBuilder.CreateDomain("Неможливо провести revoke", "Токен вже не активний, ротація не можлива"));
        RevokedAt = DateTime.UtcNow;
        RevokedByIp = revokedByIp;
        
        return Result.Success();
    }
    
    public Result Rotate(string revokedByIp, Guid newTokenId)
    {
        if (!IsActive) return Result.Failure(ErrorBuilder.CreateDomain("Ротація неможлива", "Токен неактивний" ));

        Revoke(revokedByIp);
        ReplacedByTokenId = newTokenId;

        return Result.Success();
    }

    public Result CompareFingerprint(DeviceFingerprint fingerprint) => fingerprint == Fingerprint
        ? Result.Success()
        : Result.Failure(ErrorBuilder.CreateDomain("DeviceFingerprint не співпадають", "Ідентифікатори пристроїв не співпадають, аутентифікуйтесь ще раз"));
}