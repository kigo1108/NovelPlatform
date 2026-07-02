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

            builder.Property(e => e.Price).HasPrecision(18, 2);

            builder.HasOne<Novel>()
                .WithMany()
                .HasForeignKey(e => e.NovelId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
