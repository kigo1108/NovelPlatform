using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.DTOs.Notifications
{
    public record NotificationDto
    (
        Guid Id,
        string Title,
        string Message,
        bool IsRead,
        NotificationType type,
        DateTime CreateDate
    )
    {
        public static NotificationDto MapToDto(Notification entity)
        {
            return new NotificationDto
            (
                Id : entity.Id,
                Title : entity.Title,
                Message : entity.Message,
                IsRead : entity.IsRead,
                type : entity.NotificationType,
                CreateDate : entity.CreatedDate
            );
        }
    }
}
