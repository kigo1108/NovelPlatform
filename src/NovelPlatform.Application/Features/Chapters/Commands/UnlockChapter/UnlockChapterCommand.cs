using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.UnlockChapter
{
    public record UnlockChapterCommand(Guid NovelId, Guid ChapterId) : IRequest<Result<ChapterDto>>;
}
