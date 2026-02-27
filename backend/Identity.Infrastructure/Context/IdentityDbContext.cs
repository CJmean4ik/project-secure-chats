using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Infrastructure.Configs;
using Identity.Infrastructure.Interceptors;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;

namespace Identity.Infrastructure.Context;

public class IdentityDbContext : BaseModuleContext<IdentityAuditInterceptor>
{
    public DbSet<User> Users { get; private set; }
    public DbSet<RefreshToken> RefreshTokens { get; private set; }

    public IdentityDbContext(IdentityAuditInterceptor auditInterceptor, DbContextOptions<IdentityDbContext> options)
        : base(auditInterceptor, options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
    }
}