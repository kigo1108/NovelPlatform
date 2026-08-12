using MediatR;
using NovelPlatform.Application.DTOs.Notifications;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Notifications.Queries.GetUnreadNotificationCount
{
    public class GetUnreadNotificationCountQueryHandler : IRequestHandler<GetUnreadNotificationCountQuery, Result<int>>
    {
        private readonly INotificationRepo _notificationRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetUnreadNotificationCountQueryHandler(INotificationRepo notificationRepo, ICurrentUserContext currentUserContext)
        {
            _notificationRepo = notificationRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<int>> Handle(GetUnreadNotificationCountQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<int>.Fail(new Error(ErrorCode.UserNotLoggedIn, "người dùng chưa đăng nhập"));
            var unreadCount = await _notificationRepo.CountUnreadAsync(userId.Value, cancellationToken);
            return Result<int>.Ok(unreadCount);
        }
    }
}
