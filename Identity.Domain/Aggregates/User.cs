using Identity.Domain.Entities;
using Identity.Domain.Specifications;
using Identity.Domain.ValueObjects;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Result;
using Shared.Specifications;

namespace Identity.Domain.Aggregates;

public class User : Entity
{
    private readonly List<RefreshToken> _refreshTokens = new List<RefreshToken>();
    
    public string Username            { get; private set; }
    
    public FullName FullName          { get; private set; }
    public string PasswordHash        { get; private set; }
    public Email Email                { get; private set; }
    public string PublicKeyEncryption { get; private set; }
    public string PublicKeySigning    { get; private set; }
    
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
    
    public static class Specs
    {
        public static Specification<User> GetByIdSpecification(Guid id) => new ByIdSpecification<User>(id);
        
        public static Specification<User> GetUsernameSpecification(string username) => new UserByUsernameSpecification(username);
        
        public static Specification<User> GetByEmailSpecification(Email email) => new UserByEmailSpecification(email);
    }
    
    protected User(string username, string passwordHash, Email email, string publicKeyEncryption, string publicKeySigning) : base()
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        PublicKeyEncryption = publicKeyEncryption;
        PublicKeySigning = publicKeySigning;
    }   
    
    public static Result<User> Create(string username, string passwordHash, Email email, string publicKeyEncryption, string publicKeySigning)
    { 
        //TODO: need add validation
        var user = new User(username, passwordHash, email, publicKeyEncryption, publicKeySigning);
        return Result<User>.Success(user);
    }
    
    public Result CreateRefreshToken(string tokenHash, DeviceFingerprint fingerprint, DateTime expiresAt)
    {
        var refreshTokenResult = RefreshToken.Create(tokenHash, fingerprint, expiresAt);
        if(refreshTokenResult.IsFailure) return Result<User>.Failure(refreshTokenResult.Error);
        
        var refreshToken = refreshTokenResult.Value!;
        _refreshTokens.Add(refreshToken);
        
        return Result.Success();
    }

    public Result RevokeRefreshToken(Guid id, string ip)
    {
        var spec = RefreshToken.Specs.GetByIdSpecification(id);
        var refreshToken = _refreshTokens.FirstOrDefault(spec.IsSatisfiedBy);
        if (refreshToken == null) return Result.Failure(ErrorBuilder.CreateDomain($"Refresh token по ідентифікатору {id} не знайдений",$"Не анулювати refreshToken у користувача {Username}"));

        var result = refreshToken.Revoke(ip);
        return result;
    }

    public bool HasOneActiveRefreshTokenForFingerprint(DeviceFingerprint fingerprint)
    {
        var refreshTokensCount =  _refreshTokens.Count(refreshToken => refreshToken.IsActive && refreshToken.Fingerprint.Equals(fingerprint));
        if (refreshTokensCount == 1) return true;
        return false;
    }
}