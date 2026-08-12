using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Notifications.Queries.GetUnreadNotificationCount
{
    public record GetUnreadNotificationCountQuery : IRequest<Result<int>>
    { }
}
