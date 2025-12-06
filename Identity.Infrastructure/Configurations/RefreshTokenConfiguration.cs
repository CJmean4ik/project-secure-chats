using Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.CreatedOn);
        builder.Property(x => x.ModifiedBy);
        builder.Property(x => x.ModifiedOn);
        
        builder.Property(x => x.TokenHash).IsRequired();
        builder.Property(x => x.ExpiresAt).IsRequired();
        
        builder.Property(x => x.RevokedByDeviceId);
        builder.Property(x => x.RevokedAt);
        builder.Property(x => x.ReplacedByTokenId);
        
        builder.OwnsOne(x => x.Fingerprint, navigationBuilder =>
        {
            navigationBuilder.WithOwner().HasForeignKey("Id");
            
            navigationBuilder.Property(p => p.Fingerprint)
                .HasColumnName("Fingerprint")
                .IsRequired();
            
            navigationBuilder.Property(p => p.IpAddress)
                .HasColumnName("IpAddress")
                .IsRequired();
            
            navigationBuilder.Property(p => p.UserAgent)
                .HasColumnName("UserAgent")
                .IsRequired();
        });

        builder.HasOne(x => x.User)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.TokenHash).IsUnique();
        builder.HasIndex(p => p.UserId);
    }
}