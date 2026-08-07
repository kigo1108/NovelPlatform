using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Domain.Repositories
{
    public interface IReadingHistoryRepo : IBaseRepository<ReadingHistory>
    {
        // TODO: Định nghĩa hàm GetByUserAndNovelAsync(Guid userId, Guid novelId, CancellationToken ct)
        // TODO: Định nghĩa hàm GetPagedHistoryByUserAsync(Guid userId, int pageIndex, int pageSize, CancellationToken ct)
        Task<ReadingHistory?> GetByUserAndNovelAsync(Guid userId, Guid novelId, CancellationToken ct = default);
        Task<(List<ReadingHistory> Items, int TotalCount)> GetPagedHistoryByUserAsync(Guid userId, int pageIndex, int pageSize, CancellationToken ct = default);
    }
}
