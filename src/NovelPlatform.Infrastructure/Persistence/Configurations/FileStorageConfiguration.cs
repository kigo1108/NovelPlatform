using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class FileStorageConfiguration : IEntityTypeConfiguration<FileStorage>
    {
        public void Configure(EntityTypeBuilder<FileStorage> builder)
        {
            builder.ToTable("FileStorages");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(500);
            builder.Property(e => e.StoredFileName).HasMaxLength(500);
            builder.Property(e => e.Extension).IsRequired().HasMaxLength(50);
            builder.Property(e => e.FilePath).HasMaxLength(1000);

            // Relate with User if UploadedById is present
            builder.HasOne(e => e.UploadedBy)
                .WithMany()
                .HasForeignKey(e => e.UploadedById)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
