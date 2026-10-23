using MediatR;
using NovelPlatform.Application.DTOs.ReadingHistorys;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;

namespace NovelPlatform.Application.Features.ReadingHistories.Queries.GetNovelReadingHistory
{
    public class GetNovelReadingHistoryQueryHandler : IRequestHandler<GetNovelReadingHistoryQuery, Result<NovelReadingProgressDto?>>
    {
        private readonly ICurrentUserContext _currentUserContext;
        private readonly INovelRepo _novelrepo;
        private readonly IReadingHistoryRepo _readingHistoryrepo;
        public GetNovelReadingHistoryQueryHandler(ICurrentUserContext currentUserContext, IReadingHistoryRepo readingHistoryrepo, INovelRepo novelrepo)
        {
            _currentUserContext = currentUserContext;
            _readingHistoryrepo = readingHistoryrepo;
            _novelrepo = novelrepo;
        }
        public async Task<Result<NovelReadingProgressDto?>> Handle(GetNovelReadingHistoryQuery request, CancellationToken ct)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<NovelReadingProgressDto?>.Fail(new Error(ErrorCode.UserNotLoggedIn, "người dùng chưa đăng nhập"));
            var novel = await _novelrepo.GetByIdAsync(request.NovelId, ct);
            if (novel == null) return Result<NovelReadingProgressDto?>.Fail(new Error(ErrorCode.NovelNotFound, "Tiểu thuyết không tồn tại"));
            var myNovelReadingHistory = await _readingHistoryrepo.GetByUserAndNovelAsync(userId.Value, request.NovelId, ct);
            var progressDto = myNovelReadingHistory != null
                ? NovelReadingProgressDto.MapToDto(myNovelReadingHistory)
                : null;
            return Result<NovelReadingProgressDto?>.Ok(progressDto);
        }
    }
}
