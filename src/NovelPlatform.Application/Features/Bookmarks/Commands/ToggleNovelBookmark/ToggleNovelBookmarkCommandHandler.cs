using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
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
        private readonly INovelRepo _novelRepo;

        public ToggleNovelBookmarkCommandHandler(ICurrentUserContext currentUserContext, INovelBookmarkRepo bookmarkrepo, INovelRepo novelRepo)
        {
            _currentUserContext = currentUserContext;
            _bookmarkrepo = bookmarkrepo;
            _novelRepo = novelRepo;
        }
        public async Task<Result> Handle(ToggleNovelBookmarkCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var isNovelExist = await _novelRepo.ExistsAsync(request.NovelId, cancellationToken);

            if (!isNovelExist)
            {
                return Result.Fail(new Error(ErrorCode.NotFound, "Bộ truyện không tồn tại."));
            }
            var bookmark = await _bookmarkrepo.GetByUserAndNovelAsync(userId.Value,request.NovelId,cancellationToken);
            if (bookmark == null)
            {
                var newbookmark = new NovelBookmark
                {
                    UserId = userId.Value,
                    NovelId = request.NovelId,
                };
                await _bookmarkrepo.AddAsync(newbookmark);
                
            }
            else
            {
                bookmark.ReceiveNotification = !bookmark.ReceiveNotification;
            }
            await _bookmarkrepo.SaveChangesAsync();
            return Result.Ok();
        }
    }
}
