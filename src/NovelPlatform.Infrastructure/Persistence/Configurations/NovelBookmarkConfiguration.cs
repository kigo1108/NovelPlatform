using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class NovelBookmarkConfiguration : IEntityTypeConfiguration<NovelBookmark>
    {
        public void Configure(EntityTypeBuilder<NovelBookmark> builder)
        {
            builder.ToTable("NovelBookmark");
            builder.HasKey(b => b.Id);
            builder.HasIndex(b => new { b.UserId, b.NovelId }).IsUnique();

            builder.HasOne(b => b.Novel)
                .WithMany()
                .HasForeignKey(b => b.NovelId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
