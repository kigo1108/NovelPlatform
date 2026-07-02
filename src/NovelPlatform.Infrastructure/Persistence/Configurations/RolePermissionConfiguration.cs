using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable("RolePermissions");
            builder.HasKey(e => e.Id);

            // Đảm bảo một Role không thể có cùng 1 PermissionKey 2 lần
            builder.HasIndex(e => new { e.RoleId, e.PermissionKey }).IsUnique();

            builder.Property(e => e.PermissionKey).IsRequired().HasMaxLength(100);
        }
    }
}
