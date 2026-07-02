using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Infrastructure.Persistence.Configurations
{
    public class UserWalletConfiguration : IEntityTypeConfiguration<UserWallet>
    {
        public void Configure(EntityTypeBuilder<UserWallet> builder)
        {
            builder.ToTable("UserWallets");
            builder.HasKey(e => e.Id);
            
            builder.HasOne<User>()
                .WithOne()
                .HasForeignKey<UserWallet>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(e => e.Balance)
                .HasPrecision(18, 2);

            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .ValueGeneratedOnAddOrUpdate();
        }
    }
}
