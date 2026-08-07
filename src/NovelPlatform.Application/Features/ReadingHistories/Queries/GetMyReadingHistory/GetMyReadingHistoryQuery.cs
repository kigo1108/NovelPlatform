using MediatR;
using NovelPlatform.Application.DTOs.ReadingHistorys;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.ReadingHistories.Queries.GetMyReadingHistory
{
    public record GetMyReadingHistoryQuery(int PageIndex, int PageSize) : IRequest<Result<ResultPaging<ReadingHistoryDto>>>;
}
