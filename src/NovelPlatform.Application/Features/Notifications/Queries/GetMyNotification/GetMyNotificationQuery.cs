using MediatR;
using NovelPlatform.Application.DTOs.Notifications;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.Features.Notifications.Queries.GetMyNotification
{
    public record GetMyNotificationQuery(int? page = 1, int? pageSize = 20, NotificationType? notificationType = null, bool? isRead = null) : IRequest<Result<ResultPaging<NotificationDto>>>
    {
    }
}
