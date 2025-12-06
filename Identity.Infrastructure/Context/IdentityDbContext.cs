using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Infrastructure.Configurations;
using Identity.Infrastructure.Guards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Shared.Abstractions;

namespace Identity.Infrastructure.Context;

public class IdentityDbContext : DbContext
{
    private readonly UserGuard? _userGuard;
    
    public DbSet<User> Users { get; private set; }
    public DbSet<RefreshToken> RefreshTokens { get; private set; }

    public IdentityDbContext(UserGuard? userGuard, DbContextOptions<IdentityDbContext> options) : base(options)
    {
        _userGuard = userGuard;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        SaveWithAudit(cancellationToken);
        return await base.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> SaveChangesAsync(Guid userId, CancellationToken cancellationToken = new CancellationToken())
    {
        SaveWithAudit(cancellationToken, userId);
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void SaveWithAudit(CancellationToken cancellationToken, Guid? userId = null)
    {
        if (_userGuard != null)
        {
            Guid currentUserId = userId ?? GetCurrentUserId();
            foreach (var entry in ChangeTracker.Entries<Entity>())
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.RecordModified(currentUserId);
                }
                
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.RecordCreated(currentUserId);  
                }
            }
        }
    }
    
    private Guid GetCurrentUserId()
    {
        var userIdResult = _userGuard!.GetCurrentUserId();
        if (userIdResult.IsFailure) throw new InvalidOperationException($"{userIdResult.Error!.Message}. {userIdResult.Error.Detail}");
            
        var userId = userIdResult.Value;
        return userId;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
    }
}