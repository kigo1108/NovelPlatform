using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
    {
        public void Configure(EntityTypeBuilder<Chapter> builder)
        {
            builder.ToTable("Chapters");
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Title).IsRequired().HasMaxLength(255);
            
            builder.Property(e => e.Views).HasDefaultValue(0);
            
            builder.Property(e => e.WordCount).HasDefaultValue(0);
            
            builder.Property(e => e.Status)
                .HasConversion<int>()
                .HasDefaultValue(NovelPlatform.Domain.Enums.ChapterStatus.Draft);

            builder.Property(e => e.Price).HasPrecision(18, 2);

            builder.HasOne(e => e.Novel)
                .WithMany(n => n.Chapters)
                .HasForeignKey(e => e.NovelId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(e => e.NovelId);
            builder.HasIndex(e => new { e.NovelId, e.ChapterNumber });
            builder.HasIndex(e => e.PublishDate);
            builder.HasIndex(e => e.CreatedDate);
        }
    }
}
