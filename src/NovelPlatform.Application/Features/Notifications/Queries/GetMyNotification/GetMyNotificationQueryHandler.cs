using MediatR;
using NovelPlatform.Application.DTOs.Notifications;
using NovelPlatform.Application.DTOs.ReadingHistorys;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovelPlatform.Application.Features.Notifications.Queries.GetMyNotification
{
    public class GetMyNotificationQueryHandler : IRequestHandler<GetMyNotificationQuery, Result<ResultPaging<NotificationDto>>>
    {
        private readonly INotificationRepo _notificationRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetMyNotificationQueryHandler(INotificationRepo notificationRepo, ICurrentUserContext currentUserContext)
        {
            _notificationRepo = notificationRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<ResultPaging<NotificationDto>>> Handle(GetMyNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<ResultPaging<NotificationDto>>.Fail(new Error(ErrorCode.UserNotLoggedIn, "người dùng chưa đăng nhập"));
            var (item, totalCount) =await _notificationRepo.GetNotificationListAsync(userId!.Value, request.page!.Value, request.pageSize!.Value, request.notificationType, request.isRead, cancellationToken);
            var dtoList = item.Select(n => NotificationDto.MapToDto(n)).ToList();
            var pagingResult = new ResultPaging<NotificationDto>().SetResponsePaging(dtoList, totalCount, request.pageSize.Value);
            return Result<ResultPaging<NotificationDto>>.Ok(pagingResult);
        }
    }
}
