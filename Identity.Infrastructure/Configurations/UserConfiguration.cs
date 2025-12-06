using Identity.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.CreatedOn);
        builder.Property(x => x.ModifiedBy);
        builder.Property(x => x.ModifiedOn);
        
        builder.Property(x => x.Username).IsRequired();
        builder.Property(x => x.PasswordHash).IsRequired();
        builder.Property(x => x.PublicKeyEncryption).IsRequired();
        builder.Property(x => x.PublicKeySigning).IsRequired();

        builder.OwnsOne(x => x.Email, navigationBuilder =>
        {
            navigationBuilder.Property(p => p.Mail)
                .HasColumnName("Email")
                .IsRequired();
            
            navigationBuilder.HasIndex(p => p.Mail).IsUnique();
        });
        
        builder.OwnsOne(x => x.FullName, navigationBuilder =>
        {
            navigationBuilder.Property(p => p.FirstName)
                .HasColumnName("FirstName")
                .IsRequired();
            navigationBuilder.Property(p => p.LastName)
                .HasColumnName("LastName")
                .IsRequired();
            navigationBuilder.Property(p => p.MiddleName)
                .HasColumnName("MiddleName");
        });
        
        builder.HasMany(x => x.RefreshTokens)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.Username).IsUnique();
        
        builder.Property(x => x.IsBlocked);
        builder.Property(x => x.BlockedUntil);
        builder.Property(x => x.BlockedCount);
        builder.Property(x => x.FailedLoginCount);
    }
}