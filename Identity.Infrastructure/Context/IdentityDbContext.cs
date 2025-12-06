using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Infrastructure.Guards;
using Microsoft.EntityFrameworkCore;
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
        if (_userGuard != null)
        {
            var userIdResult = _userGuard.GetCurrentUserId();
            if (userIdResult.IsFailure) throw new InvalidOperationException($"{userIdResult.Error!.Message}. {userIdResult.Error.Detail}");
            
            var userId = userIdResult.Value;

            foreach (var entry in ChangeTracker.Entries<Entity>())
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.RecordModified(userId);
                }
            }
        }
        
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}