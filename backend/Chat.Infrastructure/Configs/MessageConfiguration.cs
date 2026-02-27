using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Configs;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.CreatedOn);
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.ModifiedOn);
        builder.Property(x => x.ModifiedBy);

        builder.Property(x => x.SenderId);
        builder.Property(x => x.ReceiverId);
        builder.Property(x => x.CipherText).HasMaxLength(500);
        builder.Property(x => x.Nonce).HasMaxLength(250);
        builder.Property(x => x.Signature).HasMaxLength(250);
        
        builder.HasOne(x => x.Chat)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(x => x.Attachments)
            .WithOne(x => x.Message)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(x => x.SenderId);
        builder.HasIndex(x => x.ReceiverId);
    }
}