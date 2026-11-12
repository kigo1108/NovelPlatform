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
        private readonly IChapterPurchaseRepo _chapterPurchaseRepo;

        public GetChaptersByNovelQueryHandler(IChapterRepo chapterRepo, ICurrentUserContext currentUserContext, INovelRepo novelRepo, IChapterPurchaseRepo chapterPurchaseRepo)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
            _novelRepo = novelRepo;
            _chapterPurchaseRepo = chapterPurchaseRepo;
        }

        public async Task<Result<ResultPaging<ChapterDto>>> Handle(GetChaptersByNovelQuery request, CancellationToken ct)
        {
            var userId = _currentUserContext.UserId;
            var purchasedIds = new HashSet<Guid>();
            if (userId.HasValue)
            {
                purchasedIds = await _chapterPurchaseRepo.GetPurchasedChapterIdsAsync(userId.Value, request.NovelId, ct);
            }
            var (items, total) = await _chapterRepo.GetPageAsync(
                userId,
                request.NovelId,
                request.Keyword,
                request.Page,
                request.PageSize,
                request.status,
                request.isAscending,
                ct);
            var dtoList = items.Select(c => {
                var dto = ChapterDto.MapToDto(c, string.Empty);
                dto.IsPurchased = purchasedIds.Contains(c.Id);
                return dto;
            }).ToList();
            var resultPaging = new ResultPaging<ChapterDto>()
                .SetResponsePaging(dtoList, total, request.PageSize);
            return Result<ResultPaging<ChapterDto>>.Ok(resultPaging);

        }
    }
}
