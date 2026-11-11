using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public record GetNovelsPublicQuery(
        int PageNumber = 1,
        int PageSize = 10,
        Guid? AuthorId = null,
        Guid? UploaderId = null,
        NovelType? type = null,
        NovelStatus? Status = null,
        string? SearchKeyword = null,
        Guid? GenreId = null,
        NovelSortBy? SortBy = null
    ) : IRequest<Result<ResultPaging<NovelDto>>>;
}
