using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Notifications.Commands.MarkNotificationAsRead
{
    public class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, Result>
    {
        private readonly ICurrentUserContext _currentUserContext;
        private readonly INotificationRepo _notificationRepo;
        public MarkNotificationAsReadCommandHandler(ICurrentUserContext userContext, INotificationRepo notificationRepo)
        {
            _currentUserContext = userContext;
            _notificationRepo = notificationRepo;
        }

        public async Task<Result> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
        {
            var noti = await _notificationRepo.GetByIdAsync(request.notiId);
            if (noti == null) return Result.Fail(new Error(ErrorCode.NotificationNotFound, "không tìm thấy thông báo"));
            var userId = _currentUserContext.UserId;
            if (noti.UserId != userId) return Result.Fail(new Error(ErrorCode.CantReadNotificationOtherUser, "không tìm thấy thông báo"));
            noti.IsRead = true;
            await _notificationRepo.AddAsync(noti);
            await _notificationRepo.SaveChangesAsync();
            return Result.Ok();
        }
    }
}
