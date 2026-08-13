using MediatR;
using NovelPlatform.Application.DTOs.BookMark;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Bookmarks.Queries.GetMyBookmarkedNovels
{
    public record GetMyBookmarkedNovelsQuery(int Page = 1, int PageSize = 20) : IRequest<Result<ResultPaging<NovelBookmarkDto>>>;
}
