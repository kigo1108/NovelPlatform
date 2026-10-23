using MediatR;
using NovelPlatform.Application.DTOs.ReadingHistorys;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.ReadingHistories.Queries.GetNovelReadingHistory
{
    public record GetNovelReadingHistoryQuery(Guid NovelId) : IRequest<Result<NovelReadingProgressDto?>>;
}
