using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class NovelGenreConfiguration : IEntityTypeConfiguration<NovelGenre>
    {
        public void Configure(EntityTypeBuilder<NovelGenre> builder)
        {
            builder.ToTable("NovelGenres");

            // Thiết lập Khóa chính gồm 2 cột
            builder.HasKey(ng => new { ng.NovelId, ng.GenreId });

            // Cấu hình quan hệ với Novel
            builder.HasOne(ng => ng.Novel)
                .WithMany(n => n.NovelGenres)
                .HasForeignKey(ng => ng.NovelId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình quan hệ với Genre
            builder.HasOne(ng => ng.Genre)
                .WithMany(g => g.NovelGenres)
                .HasForeignKey(ng => ng.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
