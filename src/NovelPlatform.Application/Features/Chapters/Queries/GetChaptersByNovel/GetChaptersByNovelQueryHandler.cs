using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Linq;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChaptersByNovel
{
    public class GetChaptersByNovelQueryHandler : IRequestHandler<GetChaptersByNovelQuery, Result<ResultPaging<ChapterDto>>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly INovelRepo _novelRepo;

        public GetChaptersByNovelQueryHandler(IChapterRepo chapterRepo, ICurrentUserContext currentUserContext, INovelRepo novelRepo)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
            _novelRepo = novelRepo;
        }

        public async Task<Result<ResultPaging<ChapterDto>>> Handle(GetChaptersByNovelQuery request, CancellationToken ct)
        {
            var userId = _currentUserContext.UserId;
            var (items, total) = await _chapterRepo.GetPageAsync(
                userId!.Value,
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
