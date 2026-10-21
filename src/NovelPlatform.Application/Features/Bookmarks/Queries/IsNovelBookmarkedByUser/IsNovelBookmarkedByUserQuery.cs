using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Bookmarks.Queries.IsStoryBookmarkedByUser
{
    public record IsNovelBookmarkedByUserQuery(Guid NovelId) : IRequest<Result<bool>>;
}
