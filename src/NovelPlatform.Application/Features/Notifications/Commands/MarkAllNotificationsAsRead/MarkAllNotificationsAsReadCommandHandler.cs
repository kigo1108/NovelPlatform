using MediatR;
using NovelPlatform.Application.DTOs.Notifications;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.IO.Pipes;
using System.Reflection.Metadata.Ecma335;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Notifications.Commands.MarkAllNotificationsAsRead
{
    public class MarkAllNotificationsAsReadCommandHandler : IRequestHandler<MarkAllNotificationsAsReadCommand, Result<int>>
    {
        private readonly INotificationRepo _notificationRepo;
        private readonly ICurrentUserContext _currentUserContext;
        public MarkAllNotificationsAsReadCommandHandler(INotificationRepo notificationRepo, ICurrentUserContext currentUserContext)
        {
            _notificationRepo = notificationRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<int>> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<int>.Fail(new Error(ErrorCode.UserNotLoggedIn, "người dùng chưa đăng nhập"));
            var notis = await _notificationRepo.MarkAllAsReadAsync(userId.Value, cancellationToken);
            return Result<int>.Ok(notis);

        }
    }
}
