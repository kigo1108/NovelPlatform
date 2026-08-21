using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelNotification
{
    public class ToogleNovelNotificationCommandHandler : IRequestHandler<ToogleNovelNotificationCommand, Result>
    {
        private readonly INovelBookmarkRepo _bookmarkRepo;
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public ToogleNovelNotificationCommandHandler(ICurrentUserContext currentUserContext, INovelBookmarkRepo bookmarkRepo, INovelRepo novelRepo)
        {
            _currentUserContext = currentUserContext;
            _bookmarkRepo = bookmarkRepo;
            _novelRepo = novelRepo;
        }

        public async Task<Result> Handle(ToogleNovelNotificationCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var novel = await _novelRepo.ExistsAsync(request.NovelId, cancellationToken);

            if (!novel)
            {
                return Result.Fail(new Error(ErrorCode.NotFound, "Bộ truyện không tồn tại."));
            }
            var bookmark = await _bookmarkRepo.GetByUserAndNovelAsync(userId.Value, request.NovelId, cancellationToken);
            if (bookmark == null)
            {
                return Result.Fail(new Error(ErrorCode.BookMarkNotFound, "Bạn chưa đăng kí theo dõi truyện này"));
            }
            else
            {
                bookmark.ReceiveNotification = !bookmark.ReceiveNotification;
            }
            await _bookmarkRepo.SaveChangesAsync();
            return Result.Ok();
        }
    }
}
