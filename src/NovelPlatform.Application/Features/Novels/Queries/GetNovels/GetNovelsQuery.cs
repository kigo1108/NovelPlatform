using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public record GetNovelsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        Guid? AuthorId = null,
        NovelStatus? Status = null,
        bool IsApproved = true,
        string? SearchKeyword = null
    ) : IRequest<Result<ResultPaging<NovelDto>>>;
}
