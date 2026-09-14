using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NovelPlatform.API.Extensions
{
    public static class HealthCheckServiceExtensions
    {
        public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddMySql(configuration.GetConnectionString("DefaultConnection")!)
                .AddRedis(configuration.GetConnectionString("Redis")!);

            return services;
        }
    }
}
