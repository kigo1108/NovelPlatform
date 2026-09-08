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
        NovelType? type = null,
        NovelStatus? Status = null,
        string? SearchKeyword = null,
        NovelPlatform.Domain.Enums.NovelSortBy? SortBy = null
    ) : IRequest<Result<ResultPaging<NovelDto>>>;
}
