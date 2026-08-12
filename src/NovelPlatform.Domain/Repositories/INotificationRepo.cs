using Microsoft.VisualBasic;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using System.Security.Cryptography;

namespace NovelPlatform.Domain.Repositories
{
    public interface INotificationRepo : IBaseRepository<Notification>
    {
        Task<(List<Notification> Items, int TotalCount)> GetNotificationListAsync(Guid UserId, int Page, int PageSize, NotificationType? notificationType, bool? isRead, CancellationToken ct = default);
        Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);
        Task<int> CountUnreadAsync(Guid UserId, CancellationToken ct= default);
    }
}
