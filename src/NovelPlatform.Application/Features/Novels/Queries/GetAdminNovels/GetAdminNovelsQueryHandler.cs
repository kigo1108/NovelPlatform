using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public class GetAdminNovelsQueryHandler : IRequestHandler<GetAdminNovelsQuery, Result<ResultPaging<NovelDto>>>
    {
        private readonly INovelRepo _novelRepo;

        public GetAdminNovelsQueryHandler(INovelRepo novelRepo)
        {
            _novelRepo = novelRepo;
        }

        public async Task<Result<ResultPaging<NovelDto>>> Handle(GetAdminNovelsQuery request, CancellationToken ct)
        {
            var (items, totalCount) = await _novelRepo.GetNovelsPagingAsync(
                request.PageNumber, 
                request.PageSize, 
                request.AuthorId,
                null,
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
