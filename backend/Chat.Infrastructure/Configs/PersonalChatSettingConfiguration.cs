using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Configs;

public class PersonalChatSettingConfiguration  : IEntityTypeConfiguration<PersonalChatSetting>
{
    public void Configure(EntityTypeBuilder<PersonalChatSetting> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.CreatedOn);
        builder.Property(x => x.ModifiedBy);
        builder.Property(x => x.ModifiedOn);
        
        builder.Property(x => x.Title);
        builder.Property(x => x.RecipientId);
        builder.Property(x => x.CreatorId);
        builder.Property(x => x.IsMuted);
        builder.Property(x => x.IsPinned);
        builder.Property(x => x.UnreadCount);
        
        builder.HasOne(x => x.Chat)
            .WithMany(x => x.PersonalChatSettings)
            .HasForeignKey(x =>  x.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.RecipientId);
        builder.HasIndex(x => x.CreatorId);
    }
}