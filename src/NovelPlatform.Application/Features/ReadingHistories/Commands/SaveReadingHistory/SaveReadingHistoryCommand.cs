using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.ReadingHistories.Commands.SaveReadingHistory
{
    public record SaveReadingHistoryCommand(Guid UserId ,Guid NovelId, Guid ChapterId, int chapterNumber) : IRequest<Result<bool>>;
}
