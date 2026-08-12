using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.Interfaces
{
    public interface INotificationService
    {
        Task<bool> SendNotificationToUserAsync(Guid userId, string title, string message, NotificationType notificationType, CancellationToken ct = default);
        Task<bool> SendNotificationToUsersAsync(List<Guid> userIds, string title, string message, NotificationType notificationType, CancellationToken ct = default);
    }
}
