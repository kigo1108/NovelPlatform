using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NovelPlatform.Application.Behaviors;
using NovelPlatform.Application.Interfaces;
using System.Reflection;

namespace NovelPlatform.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(
            cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddScoped<NovelPlatform.Application.Jobs.ISendChapterNotificationJob, NovelPlatform.Application.Jobs.SendChapterNotificationJob>();
        services.AddScoped<NovelPlatform.Application.Jobs.ISendNovelCreatedNotificationJob, NovelPlatform.Application.Jobs.SendNovelCreatedNotificationJob>();
        return services;
    }
}
