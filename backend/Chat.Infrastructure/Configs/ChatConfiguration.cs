using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Configs;

public class ChatConfiguration : IEntityTypeConfiguration<Domain.Aggregates.Chat>
{
    public void Configure(EntityTypeBuilder<Domain.Aggregates.Chat> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.CreatedOn);
        builder.Property(x => x.ModifiedBy);
        builder.Property(x => x.ModifiedOn);

        builder.Property(x => x.LastMessageAt);
        builder.Property(x => x.LastMessageBy);
        
        builder.Property(x => x.CreatorId);
        builder.Property(x => x.RecipientId);
        
        builder.HasMany(x => x.PersonalChatSettings)
            .WithOne(x => x.Chat)
            .HasForeignKey(x => x.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(x => x.Messages)
            .WithOne(x => x.Chat)
            .HasForeignKey(x => x.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.RecipientId);
        builder.HasIndex(x => x.CreatorId);
    }
}