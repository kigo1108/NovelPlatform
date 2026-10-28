using Amazon.S3.Model;
using Microsoft.AspNetCore.SignalR;
using NovelPlatform.API.Hubs;
using NovelPlatform.Application.DTOs.Notifications;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly INotificationRepo _notificationRepo;
        public NotificationService(IHubContext<NotificationHub> hubContext, INotificationRepo notificationRepo)
        {
            _hubContext = hubContext;
            _notificationRepo = notificationRepo;
        }
        public async Task<bool> SendNotificationToUserAsync(Guid userId, string title, string message, NotificationType notificationType, CancellationToken ct = default)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                NotificationType = notificationType,
                CreatedDate = DateTime.UtcNow
            };
            await _notificationRepo.AddAsync(notification, ct);
            await _notificationRepo.SaveChangesAsync(ct);

            // Gửi thông báo đến người dùng thông qua SignalR
            await _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", NotificationDto.MapToDto(notification), ct);
            return true;
        }

        public async Task<bool> SendNotificationToUsersAsync(List<Guid> userIds, string title, string message, NotificationType notificationType, CancellationToken ct = default)
        {
            if (userIds == null || !userIds.Any()) return false;
            var notifications = userIds.Select(userId => new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                NotificationType = notificationType,
                CreatedDate = DateTime.UtcNow
            }).ToList();    
            await _notificationRepo.AddRangeAsync(notifications, ct);
            var result = await _notificationRepo.SaveChangesAsync(ct);

            // Gửi thông báo đến người dùng thông qua SignalR
            var sendTasks = notifications.Select(notification => _hubContext.Clients.User(notification.UserId.ToString())
                .SendAsync("ReceiveNotification", NotificationDto.MapToDto(notification), ct)
                );
            await Task.WhenAll(sendTasks);
            return result;
        }
    }
}
