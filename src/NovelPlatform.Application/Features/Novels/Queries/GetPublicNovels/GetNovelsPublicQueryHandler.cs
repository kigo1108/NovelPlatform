using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovels
{
    public class GetNovelsPublicQueryHandler : IRequestHandler<GetNovelsPublicQuery, Result<ResultPaging<NovelDto>>>
    {
        private readonly INovelRepo _novelRepo;

        public GetNovelsPublicQueryHandler(INovelRepo novelRepo)
        {
            _novelRepo = novelRepo;
        }

        public async Task<Result<ResultPaging<NovelDto>>> Handle(GetNovelsPublicQuery request, CancellationToken ct)
        {
            var (items, totalCount) = await _novelRepo.GetNovelsPagingAsync(
                request.PageNumber, 
                request.PageSize, 
                request.AuthorId, 
                request.UploaderId,
                request.type,
                request.Status, 
                true,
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
