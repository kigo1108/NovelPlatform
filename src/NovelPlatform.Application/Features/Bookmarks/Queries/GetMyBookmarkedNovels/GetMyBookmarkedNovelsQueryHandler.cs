using MediatR;
using NovelPlatform.Application.DTOs.BookMark;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Bookmarks.Queries.GetMyBookmarkedNovels
{
    public class GetMyBookmarkedNovelsQueryHandler : IRequestHandler<GetMyBookmarkedNovelsQuery, Result<ResultPaging<NovelBookmarkDto>>>
    {
        private readonly INovelBookmarkRepo _bookmarkRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetMyBookmarkedNovelsQueryHandler(ICurrentUserContext currentUserContext, INovelBookmarkRepo bookmarkRepo)
        {
            _currentUserContext = currentUserContext;
            _bookmarkRepo = bookmarkRepo;
        }

        public async Task<Result<ResultPaging<NovelBookmarkDto>>> Handle(GetMyBookmarkedNovelsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<ResultPaging<NovelBookmarkDto>>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var (items, TotalCount) =await _bookmarkRepo.GetMyBookmarksAsync(userId.Value, request.Page, request.PageSize, cancellationToken);
            var dtolist = items.Select(h =>NovelBookmarkDto.MapToDto(h.Bookmark, h.NovelTitle)).ToList();
            var pagingResult = new ResultPaging<NovelBookmarkDto>().SetResponsePaging(dtolist, TotalCount, request.PageSize);
            return Result<ResultPaging<NovelBookmarkDto>>.Ok(pagingResult);
        }
    }
}
