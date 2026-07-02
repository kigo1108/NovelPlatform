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
        }
    }
}
