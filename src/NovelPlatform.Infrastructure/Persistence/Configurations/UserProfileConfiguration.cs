using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.DisplayName).HasMaxLength(100);
            builder.Property(e => e.AvatarUrl).HasMaxLength(500);
            builder.Property(e => e.Bio).HasMaxLength(1000);
        }
    }
}
