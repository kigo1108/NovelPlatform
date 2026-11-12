using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChaptersByNovel
{
    public record GetChaptersByNovelQuery(Guid NovelId, string? Keyword , int Page = 1, int PageSize = 20, ChapterStatus? status = ChapterStatus.Published, bool isAscending = true) : IRequest<Result<ResultPaging<ChapterDto>>>;
}
