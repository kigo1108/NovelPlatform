using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.CreateChapter
{
    public record CreateChapterCommand(Guid NovelId, int ChapterNumber, string Title, decimal price, string Content
    ) : IRequest<Result<ChapterDto>>;
}
