using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelBookmark
{
    public class ToggleNovelBookmarkCommandHandler : IRequestHandler<ToggleNovelBookmarkCommand, Result>
    {
        private readonly INovelBookmarkRepo _bookmarkrepo;
        private readonly ICurrentUserContext _currentUserContext;

        public ToggleNovelBookmarkCommandHandler(ICurrentUserContext currentUserContext, INovelBookmarkRepo bookmarkrepo)
        {
            _currentUserContext = currentUserContext;
            _bookmarkrepo = bookmarkrepo;
        }
        public async Task<Result> Handle(ToggleNovelBookmarkCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var bookmark = await _bookmarkrepo.GetByUserAndNovelAsync(userId.Value,request.NovelId,cancellationToken);
            if (bookmark == null) return Result.Fail(new Error(ErrorCode.BookMarkNotFound, "Không tìm thấy bookmark"));
            bookmark.ReceiveNotification = !bookmark.ReceiveNotification;
            return Result.Ok();
        }
    }
}
