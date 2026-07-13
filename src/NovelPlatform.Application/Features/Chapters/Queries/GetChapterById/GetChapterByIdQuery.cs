using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChapterById
{
    public record GetChapterByIdQuery(Guid ChapterId) : IRequest<Result<ChapterDto>>;
}
