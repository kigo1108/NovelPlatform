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
            builder.HasIndex(e => e.Slug).IsUnique();
            builder.HasIndex(e => e.TotalViews);
            builder.HasIndex(e => e.AverageRating);
            builder.HasIndex(e => e.TotalBookmarks);
            builder.HasIndex(e => e.CreatedDate);

            builder.Property(e => e.Title).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Status).IsRequired().HasMaxLength(50).HasConversion<string>();
            builder.Property(e => e.Description).HasMaxLength(4000);

            // N-1 with Author (Tác giả gốc)
            builder.HasOne(x => x.Author)
                .WithMany(x => x.Novels)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // N-1 with User (Uploader)
            builder.HasOne(x => x.Uploader)
                .WithMany(u => u.UploadedNovels)
                .HasForeignKey(x => x.UploaderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.CoverFile)
                .WithMany()
                .HasForeignKey(e => e.CoverFileId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
