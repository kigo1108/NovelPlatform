using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class NovelConfiguration : IEntityTypeConfiguration<Novel>
    {
        public void Configure(EntityTypeBuilder<Novel> builder)
        {
            builder.ToTable("Novels");
            builder.HasKey(e => e.Id);
            
            builder.HasIndex(e => new { e.Status, e.TotalViews });

            builder.Property(e => e.Title).IsRequired().HasMaxLength(500);
            builder.Property(e => e.Status).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Description).HasMaxLength(4000);

            builder.HasOne(e => e.Author)
                .WithMany()
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CoverFile)
                .WithMany()
                .HasForeignKey(e => e.CoverFileId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
