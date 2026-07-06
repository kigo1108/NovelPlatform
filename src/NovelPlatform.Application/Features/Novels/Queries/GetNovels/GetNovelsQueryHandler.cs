using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public class GetNovelsQueryHandler : IRequestHandler<GetNovelsQuery, Result<ResultPaging<NovelDto>>>
    {
        private readonly INovelRepo _novelRepo;

        public GetNovelsQueryHandler(INovelRepo novelRepo)
        {
            _novelRepo = novelRepo;
        }

        public async Task<Result<ResultPaging<NovelDto>>> Handle(GetNovelsQuery request, CancellationToken ct)
        {
            var (items, totalCount) = await _novelRepo.GetNovelsPagingAsync(
                request.PageNumber, 
                request.PageSize, 
                request.AuthorId, 
                request.Status, 
                request.IsApproved,
                request.SearchKeyword, 
                ct);

            var dtoList = items.Select(n => NovelDto.MapToDto(n)).ToList();

            var pagingResult = new ResultPaging<NovelDto>().SetResponsePaging(dtoList, totalCount, request.PageSize);

            return Result<ResultPaging<NovelDto>>.Ok(pagingResult);
        }
    }
}
