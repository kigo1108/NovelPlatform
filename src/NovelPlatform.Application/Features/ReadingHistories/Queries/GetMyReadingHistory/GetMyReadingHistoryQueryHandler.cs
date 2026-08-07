using MediatR;
using NovelPlatform.Application.DTOs.ReadingHistorys;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.ReadingHistories.Queries.GetMyReadingHistory
{
    public class GetMyReadingHistoryQueryHandler : IRequestHandler<GetMyReadingHistoryQuery, Result<ResultPaging<ReadingHistoryDto>>>
    {
        private readonly IReadingHistoryRepo _readingHistoryRepo;
        private readonly ICurrentUserContext _currentUserContext;
        public GetMyReadingHistoryQueryHandler(IReadingHistoryRepo readingHistoryRepo, ICurrentUserContext currentUserContext)
        {
            _readingHistoryRepo = readingHistoryRepo;
            _currentUserContext = currentUserContext;
        }
        public async Task<Result<ResultPaging<ReadingHistoryDto>>> Handle(GetMyReadingHistoryQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<ResultPaging<ReadingHistoryDto>>.Fail(new Error(ErrorCode.UserNotLoggedIn, "người dùng chưa đăng nhập"));
            var (items, totalCount) = await _readingHistoryRepo.GetPagedHistoryByUserAsync(userId.Value, request.PageIndex, request.PageSize, cancellationToken);
            var dtoList = items.Select(h => ReadingHistoryDto.MapToDto(h)).ToList();
            var pagingResult = new ResultPaging<ReadingHistoryDto>().SetResponsePaging(dtoList, totalCount, request.PageSize);
            return Result<ResultPaging<ReadingHistoryDto>>.Ok(pagingResult);
        }
    }
}
