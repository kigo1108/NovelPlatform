using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Linq;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChaptersByNovel
{
    public class GetChaptersByNovelQueryHandler : IRequestHandler<GetChaptersByNovelQuery, Result<ResultPaging<ChapterDto>>>
    {
        private readonly IChapterRepo _chapterRepo;

        public GetChaptersByNovelQueryHandler(IChapterRepo chapterRepo)
        {
            _chapterRepo = chapterRepo;
        }

        public async Task<Result<ResultPaging<ChapterDto>>> Handle(GetChaptersByNovelQuery request, CancellationToken ct)
        {
            var (items, total) = await _chapterRepo.GetPageAsync(
                request.NovelId,
                request.Keyword,
                request.Page,
                request.PageSize,
                request.status,
                ct);
            var dtoList = items.Select(c => ChapterDto.MapToDto(c, string.Empty)).ToList();
            var resultPaging = new ResultPaging<ChapterDto>()
                .SetResponsePaging(dtoList, total, request.PageSize);
            return Result<ResultPaging<ChapterDto>>.Ok(resultPaging);

        }
    }
}
