using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Notifications.Commands.MarkAllNotificationsAsRead
{
    public class MarkAllNotificationsAsReadCommand : IRequest<Result<int>>
    {
    }
}
