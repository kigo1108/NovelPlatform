using NovelPlatform.API.Services;
using NovelPlatform.Application.Interfaces;

namespace NovelPlatform.API.Extensions
{
    public static class ApiServiceExtensionService
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddScoped<INotificationService, NotificationService>();
            return services;
        }
    }
}
