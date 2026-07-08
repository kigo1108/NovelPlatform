using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Domain.Repositories
{
    public interface IChapterRepo : IBaseRepository<Chapter>
    {
        Task<bool> IsChapterNumberExistsAsync(Guid novelId, int chapterNumber, CancellationToken ct = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
