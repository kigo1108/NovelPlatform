using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.DTOs.Notifications
{
    public record NotificationDto
    (
        Guid Id,
        string Title,
        string Message,
        bool IsRead,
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
                CreateDate : entity.CreatedDate
            );
        }
    }
}
