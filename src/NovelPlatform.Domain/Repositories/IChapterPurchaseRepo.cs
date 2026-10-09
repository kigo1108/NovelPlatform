using NovelPlatform.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IChapterPurchaseRepo
    {
        Task<ChapterPurchase?> GetPurchaseAsync(Guid userId, Guid chapterId, CancellationToken cancellationToken = default);
        Task AddAsync(ChapterPurchase purchase, CancellationToken cancellationToken = default);
        Task <HashSet<Guid>> GetPurchasedChapterIdsAsync(Guid userId,Guid novelId, CancellationToken cancellationToken = default);
    }
}
