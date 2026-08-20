using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.DeleteChapter
{
    public record DeleteChapterCommand(Guid ChapterId) : IRequest<Result>;
}
