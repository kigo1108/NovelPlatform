using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Domain.Repositories
{
    public interface IReadingHistoryRepo : IBaseRepository<ReadingHistory>
    {
        Task<ReadingHistory?> GetByUserAndNovelAsync(Guid userId, Guid novelId, CancellationToken ct = default);
        Task<(List<ReadingHistory> Items, int TotalCount)> GetPagedHistoryByUserAsync(Guid userId, int pageIndex, int pageSize, CancellationToken ct = default);
    }
}
