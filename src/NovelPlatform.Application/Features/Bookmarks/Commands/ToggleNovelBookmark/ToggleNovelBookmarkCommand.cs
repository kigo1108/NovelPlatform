using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelBookmark
{
    public record ToggleNovelBookmarkCommand(Guid NovelId) : IRequest<Result<bool>>;
}
