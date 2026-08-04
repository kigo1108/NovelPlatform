using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class ChapterPurchaseConfiguration : IEntityTypeConfiguration<ChapterPurchase>
    {
        public void Configure(EntityTypeBuilder<ChapterPurchase> builder)
        {
            builder.ToTable("ChapterPurchases");
            
            // Composite Primary Key để 1 user không thể mua 1 chương 2 lần
            builder.HasKey(cp => new { cp.UserId, cp.ChapterId });

            builder.HasOne(cp => cp.User)
                .WithMany()
                .HasForeignKey(cp => cp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cp => cp.Chapter)
                .WithMany()
                .HasForeignKey(cp => cp.ChapterId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(cp => cp.Price)
                .HasPrecision(18, 2);
        }
    }
}
