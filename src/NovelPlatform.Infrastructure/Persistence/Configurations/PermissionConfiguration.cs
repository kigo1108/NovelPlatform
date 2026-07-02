using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Key).IsRequired().HasMaxLength(100);
            builder.HasIndex(e => e.Key).IsUnique();

            builder.Property(e => e.Label).IsRequired().HasMaxLength(200);
            builder.Property(e => e.ResourceGroup).IsRequired().HasMaxLength(50);
            builder.Property(e => e.Description).HasMaxLength(500);
        }
    }
}
