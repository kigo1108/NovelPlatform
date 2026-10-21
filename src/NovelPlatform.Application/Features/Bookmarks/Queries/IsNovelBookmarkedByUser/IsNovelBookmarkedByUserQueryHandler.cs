using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.IO.Pipes;

namespace NovelPlatform.Application.Features.Bookmarks.Queries.IsStoryBookmarkedByUser
{
    public class IsNovelBookmarkedByUserQueryHandler : IRequestHandler<IsNovelBookmarkedByUserQuery, Result<bool>>
    {
        private readonly INovelBookmarkRepo _novelBookmarkRepo;
        private readonly ICurrentUserContext _currentUserContext;
        public IsNovelBookmarkedByUserQueryHandler(INovelBookmarkRepo novelBookmarkRepo, ICurrentUserContext currentUserContext)
        {
            _novelBookmarkRepo = novelBookmarkRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<bool>> Handle(IsNovelBookmarkedByUserQuery request, CancellationToken ct)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null)
                return Result<bool>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Bạn cần đăng nhập để có thể xem trạng thái lưu truyện"));
            var bookmark = await _novelBookmarkRepo.GetByUserAndNovelAsync(userId.Value, request.NovelId, ct);
            return Result<bool>.Ok(bookmark != null);

        }
    }
}
