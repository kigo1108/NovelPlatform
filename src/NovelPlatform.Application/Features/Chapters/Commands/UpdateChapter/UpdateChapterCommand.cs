using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.UpdateChapter
{
    public record UpdateChapterCommand(
        Guid NovelId,
        Guid ChapterId,
        string Title,
        string? Content,
        decimal Price
    ) : IRequest<Result<ChapterDto>>;
}
