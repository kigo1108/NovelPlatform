using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NovelPlatform.API.Extensions
{
    public static class CorsServiceExtensions
    {
        public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration configuration)
        {
            // TODO: Đọc mảng AllowedOrigins từ appsettings.json (section "Cors:AllowedOrigins")
            var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.SetIsOriginAllowed(allowedOrigins => true) 
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });
            return services;
        }
    }
}
