using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class ReadingHistoryConfiguration : IEntityTypeConfiguration<ReadingHistory>
    {
        public void Configure(EntityTypeBuilder<ReadingHistory> builder)
        {
            builder.ToTable("ReadingHistories");
            builder.HasKey(e => e.Id);
            
            builder.HasIndex(e => new { e.UserId, e.NovelId }).IsUnique();
            
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Novel>()
                .WithMany()
                .HasForeignKey(e => e.NovelId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
