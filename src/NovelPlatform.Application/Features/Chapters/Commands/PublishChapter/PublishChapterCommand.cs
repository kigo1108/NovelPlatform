using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.PublishChapter
{
    public record PublishChapterCommand(Guid ChapterId, bool IsSystemCall = false) : IRequest<Result>;
}
