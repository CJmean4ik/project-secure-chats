using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Configs;

public class FileMessageConfiguration : IEntityTypeConfiguration<FileMessage>
{
    public void Configure(EntityTypeBuilder<FileMessage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.CreatedOn);
        builder.Property(x => x.CreatedBy);
        builder.Property(x => x.ModifiedOn);
        builder.Property(x => x.ModifiedBy);
        
        builder.Property(x => x.Nonce);
        builder.Property(x => x.Tag);
        builder.Property(x => x.RelativePath);

        builder.OwnsOne(x => x.Meta, navigationBuilder =>
        {
            navigationBuilder.Property(p => p.Name)
                .HasColumnName("Name")
                .IsRequired();
            
            navigationBuilder.Property(p => p.Size)
                .HasColumnName("Size")
                .IsRequired();
            
            navigationBuilder.Property(p => p.Extension)
                .HasColumnName("Extension")
                .IsRequired();
            
            navigationBuilder.Property(p => p.Mime)
                .HasColumnName("Mime")
                .IsRequired();
        });

        builder.HasOne(x => x.Message)
            .WithMany(x => x.Attachments)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}