using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Novel> Novels => Set<Novel>();
        public DbSet<Chapter> Chapters => Set<Chapter>();
        public DbSet<User> Users => Set<User>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<FileStorage> FileStorages => Set<FileStorage>();
        public DbSet<UserWallet> UserWallets => Set<UserWallet>();
        public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
        public DbSet<ReadingHistory> ReadingHistories => Set<ReadingHistory>();
        public DbSet<ChapterPurchase> ChapterPurchases => Set<ChapterPurchase>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<NovelBookmark> NovelBookmarks => Set<NovelBookmark>();
        public DbSet<NovelReview> NovelReviews => Set<NovelReview>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<NovelGenre> NovelGenres => Set<NovelGenre>();

        // RBAC
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
        public DbSet<Author> Authors => Set<Author>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var idProp = entityType.FindProperty("Id");
                if (idProp != null && idProp.ClrType == typeof(Guid))
                {
                    idProp.SetValueGeneratorFactory((_, _) => new NovelPlatform.Infrastructure.Persistence.ValueGenerators.UuidV7ValueGenerator());
                }

                // Global Query Filter cho Soft Delete
                if (typeof(FullAuditEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                    var propertyMethodInfo = typeof(Microsoft.EntityFrameworkCore.EF).GetMethod("Property")!.MakeGenericMethod(typeof(bool));
                    var isDeletedProperty = System.Linq.Expressions.Expression.Call(propertyMethodInfo, parameter, System.Linq.Expressions.Expression.Constant("IsDeleted"));
                    var compareExpression = System.Linq.Expressions.Expression.MakeBinary(System.Linq.Expressions.ExpressionType.Equal, isDeletedProperty, System.Linq.Expressions.Expression.Constant(false));
                    var lambda = System.Linq.Expressions.Expression.Lambda(compareExpression, parameter);
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }


    }
}
