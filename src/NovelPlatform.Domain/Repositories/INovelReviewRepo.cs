using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Domain.Repositories
{
    public interface INovelReviewRepo : IBaseRepository<NovelReview>
    {
        Task<bool> NovelReviewExistsAsync(Guid novelId, Guid userId, CancellationToken ct = default);
        Task<(List<NovelReview>Items,int TotalCount)> GetPageNovelReviewByNovelAsync(Guid novelId,int pageIndex, int pageSize, CancellationToken ct = default);
    }
}
