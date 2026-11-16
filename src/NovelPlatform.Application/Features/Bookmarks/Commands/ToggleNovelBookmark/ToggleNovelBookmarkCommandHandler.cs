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
    public class ToggleNovelBookmarkCommandHandler : IRequestHandler<ToggleNovelBookmarkCommand, Result<bool>>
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

        public async Task<Result<bool>> Handle(ToggleNovelBookmarkCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<bool>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var novel = await _novelRepo.GetByIdAsync(request.NovelId, cancellationToken);
            bool isBoolmarked;
            if (novel == null)
            {
                return Result<bool>.Fail(new Error(ErrorCode.NotFound, "Bộ truyện không tồn tại."));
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
                novel.IncrementBookmark();
                isBoolmarked = true;
            }
            else
            {
                novel.DecrementBookmark();
                _bookmarkrepo.Delete(bookmark);
                isBoolmarked = false;
            }
            await _bookmarkrepo.SaveChangesAsync();
            return Result<bool>.Ok(isBoolmarked);
        }
    }
}
