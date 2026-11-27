using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NovelPlatform.Domain.Common;
using NovelPlatform.Infrastructure.Persistence;
using NovelPlatform.Infrastructure.Persistence.Repositories;
using StackExchange.Redis;
using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Infrastructure.Services;
using NovelPlatform.Infrastructure.Persistence.Interceptors;
using NovelPlatform.Domain.Repositories;
using Hangfire;
using Hangfire.MySql;
using MySqlConnector;
using System.Transactions;

namespace NovelPlatform.Infrastructure
{
    public static class InfrastructureExtensionService
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Đăng ký DbContext kết nối MariaDB và Interceptor
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserContext, CurrentUserContext>();
            services.AddScoped<AuditSaveChangesInterceptor>();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrEmpty(connectionString))
            {
                services.AddDbContext<ApplicationDbContext>((sp, options) =>
                {
                    options.UseMySQL(connectionString)
                           .ReplaceService<IHistoryRepository, CustomHistoryRepository>();
                           
                    var interceptor = sp.GetService<AuditSaveChangesInterceptor>();
                    if (interceptor != null)
                    {
                        options.AddInterceptors(interceptor);
                    }
                });
            }

            // 2. Cấu hình Redis Cache-Aside & ConnectionMultiplexer cho Views/Idempotency
            var redisConnectionString = configuration.GetConnectionString("Redis");
            if (!string.IsNullOrEmpty(redisConnectionString))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnectionString;
                    options.InstanceName = "NovelPlatform_";
                });

                // Đăng ký ConnectionMultiplexer sử dụng Singleton (giảm polling INFO/KeepAlive cho Upstash Free)
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    var redisOptions = ConfigurationOptions.Parse(redisConnectionString);
                    redisOptions.ConfigCheckSeconds = 0;
                    redisOptions.KeepAlive = 180;
                    redisOptions.AbortOnConnectFail = false;
                    return ConnectionMultiplexer.Connect(redisOptions);
                });

                // Đăng ký IDatabase của StackExchange.Redis để dùng cho Distributed Counter & Redlock
                services.AddScoped(sp => 
                    sp.GetRequiredService<IConnectionMultiplexer>().GetDatabase());
            }

            // Đăng ký các Repositories
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUserRepo, UserRepository>();
            services.AddScoped<IUserProfileRepo, UserProfileRepository>();
            services.AddScoped<IFileStorageRepo, FileStorageRepository>();
            services.AddScoped<INovelRepo, NovelRepository>();
            services.AddScoped<IAuthorRepo, AuthorRepository>();
            services.AddScoped<IRoleRepo, RoleRepository>();
            services.AddScoped<IPasswordHasher,PasswordHasher>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IWalletRepo, WalletRepository>();
            services.AddScoped<IWalletTransactionRepo, WalletTransactionRepository>();
            services.AddScoped<IChapterPurchaseRepo, ChapterPurchaseRepository>();
            services.AddScoped<IChapterRepo, ChapterRepository>();
            services.AddScoped<IReadingHistoryRepo, ReadingHistoryRepository>();
            services.AddScoped<INotificationRepo, NotificationRepository>();
            services.AddScoped<INovelBookmarkRepo, NovelBookmarkRepository>();
            services.AddScoped<INovelReviewRepo, NovelReviewRepository>();
            services.AddScoped<IGenreRepo, GenreRepository>();
            services.AddScoped<ICommentRepo, CommentRepository>();
            services.AddScoped<ICacheService, RedisCacheService>();
            services.AddScoped<IStorageService, MinIOService>();
            services.AddScoped<IVNPayService, VNPayService>();
            services.AddScoped<IRedisViewSyncService, RedisViewSyncService>();
            services.AddScoped<IJobSchedulerService, JobSchedulerService>();
            services.Configure<BrevoSettings>(configuration.GetSection("BrevoSettings"));
            services.AddHttpClient<IEmailService, BrevoEmailService>();
            services.AddScoped<NovelPlatform.Infrastructure.BackgroundJobs.ViewSyncJob>();


            // Đăng kí Hangfire Job và Storage (MariaDB)
            if (!string.IsNullOrEmpty(connectionString))
            {
                var hangfireConnectionBuilder = new MySqlConnectionStringBuilder(connectionString)
                {
                    AllowUserVariables = true,
                    UseXaTransactions = false
                };

                var hangfireStorageOptions = new MySqlStorageOptions
                {
                    TransactionIsolationLevel = IsolationLevel.ReadCommitted,
                    QueuePollInterval = TimeSpan.FromSeconds(15),
                    PrepareSchemaIfNecessary = true,
                    JobExpirationCheckInterval = TimeSpan.FromHours(1),
                    CountersAggregateInterval = TimeSpan.FromMinutes(5),
                    DashboardJobListLimit = 50000,
                    TransactionTimeout = TimeSpan.FromMinutes(1),
                    TablesPrefix = "Hangfire_"
                };

                services.AddHangfire(config => config
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseStorage(new MySqlStorage(hangfireConnectionBuilder.ConnectionString, hangfireStorageOptions)));

                // Thêm Server chạy job (giới hạn WorkerCount để tránh lock bảng MariaDB)
                services.AddHangfireServer(options =>
                {
                    options.WorkerCount = Math.Min(Environment.ProcessorCount * 2, 5);
                });
            }
            return services;
        }
    }
}
