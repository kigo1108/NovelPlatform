using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public record GetMyNovelsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        NovelType? type = null,
        NovelStatus? Status = null,
        bool? isApproved = null,
        string? SearchKeyword = null,
        Guid? GenreId = null,
        NovelSortBy? SortBy = null
    ) : IRequest<Result<ResultPaging<NovelDto>>>;
}
