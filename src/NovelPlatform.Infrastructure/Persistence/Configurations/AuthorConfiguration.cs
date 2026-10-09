using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Authors");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.Description)
                .HasColumnType("text");

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasConversion<string>();

            // 1-1 with FileStorage (Avatar)
            builder.HasOne(x => x.AvatarFile)
                .WithMany()
                .HasForeignKey(x => x.AvatarFileId)
                .OnDelete(DeleteBehavior.SetNull);

            // 1-N with Novels
            builder.HasMany(x => x.Novels)
                .WithOne(x => x.Author)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.Slug).IsUnique();
            builder.HasIndex(x => x.CreatedDate);
        }
    }
}
