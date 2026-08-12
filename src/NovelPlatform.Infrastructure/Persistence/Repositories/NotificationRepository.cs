using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class NotificationRepository : BaseRepository<Notification>,INotificationRepo
    {
        public NotificationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<int> CountUnreadAsync(Guid UserId, CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking()
                 .Where(n => n.UserId == UserId && !n.IsRead)
                 .CountAsync(ct);
        }

        public async Task<(List<Notification> Items, int TotalCount)> GetNotificationListAsync(Guid UserId, int Page, int PageSize, NotificationType? notificationType, bool? isRead, CancellationToken ct)
        {
            var query = _dbSet.AsNoTracking()
                .AsSplitQuery()
                .Where(n => n.UserId == UserId);
            
            if (notificationType.HasValue)
            {
                query = query.Where(n => n.NotificationType == notificationType.Value);
            }
            if (isRead.HasValue)
            {
                query = query.Where(n => n.IsRead == isRead.Value);
            }
            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(n => n.CreatedDate)
                .Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<int> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbSet
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(setters => setters.SetProperty(n => n.IsRead, true), ct);
        }
    }
}
