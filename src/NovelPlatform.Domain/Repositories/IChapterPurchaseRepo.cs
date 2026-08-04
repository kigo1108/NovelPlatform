using NovelPlatform.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IChapterPurchaseRepo
    {
        Task<ChapterPurchase?> GetPurchaseAsync(System.Guid userId, System.Guid chapterId, CancellationToken cancellationToken = default);
        Task AddAsync(ChapterPurchase purchase, CancellationToken cancellationToken = default);
    }
}
