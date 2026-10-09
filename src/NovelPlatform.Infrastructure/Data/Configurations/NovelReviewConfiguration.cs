using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Data.Configurations
{
    public class NovelReviewConfiguration : IEntityTypeConfiguration<NovelReview>
    {
        public void Configure(EntityTypeBuilder<NovelReview> builder)
        {
            builder.ToTable("NovelReviews");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Content)
                .IsRequired()
                .HasMaxLength(1000);

            // Một user chỉ có thể review 1 truyện 1 lần. Note: CreatedBy là UserId
            builder.HasIndex(x => new { x.NovelId, x.CreatedBy })
                .IsUnique();

            builder.HasOne(x => x.Novel)
                .WithMany(n => n.Reviews)
                .HasForeignKey(x => x.NovelId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.CreatedDate);
        }
    }
}
