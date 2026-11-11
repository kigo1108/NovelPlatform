using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public class GetMyNovelsQueryHandler : IRequestHandler<GetMyNovelsQuery, Result<ResultPaging<NovelDto>>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetMyNovelsQueryHandler(INovelRepo novelRepo, ICurrentUserContext currentUserContext)
        {
            _novelRepo = novelRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<ResultPaging<NovelDto>>> Handle(GetMyNovelsQuery request, CancellationToken ct)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<ResultPaging<NovelDto>>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var (items, totalCount) = await _novelRepo.GetNovelsPagingAsync(
                request.PageNumber, 
                request.PageSize, 
                null,
                CreateBy: userId,
                request.type,
                request.Status, 
                request.isApproved,
                request.SearchKeyword, 
                request.GenreId,
                request.SortBy,
                ct);

            var dtoList = items.Select(n => NovelDto.MapToDto(n)).ToList();

            var pagingResult = new ResultPaging<NovelDto>().SetResponsePaging(dtoList, totalCount, request.PageSize);

            return Result<ResultPaging<NovelDto>>.Ok(pagingResult);
        }
    }
}
