using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using System.Security.Cryptography.X509Certificates;

namespace NovelPlatform.Domain.Repositories
{
    public interface IChapterRepo : IBaseRepository<Chapter>
    {
        Task<bool> IsChapterNumberExistsAsync(Guid novelId, int chapterNumber, CancellationToken ct = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetMaxChapterNumber(Guid novelId, CancellationToken cancellationToken = default);
        Task<(List<Chapter> Items, int Total)> GetPageAsync(Guid? userId,Guid novelId, string? keyword, int page,int pageSize, ChapterStatus? status,bool isAscending = true, CancellationToken cancellationToken = default);
        Task<Chapter?> GetChapterForReadAsync(Guid chapterId, Guid? userId, CancellationToken cancellationToken = default);
        Task<Chapter?> GetChapterWithNovelAsync(Guid chapterId, CancellationToken ct = default);
        Task<Chapter?> GetLatestPublishedChapterAsync(Guid NovelId,List<Guid>? excludedIds = null, CancellationToken cancellationToken = default);
        Task<(Guid? PreviousId, Guid? NextId)> GetChapterNavigationAsync(Guid novelId, int currentChapterNumber, CancellationToken ct = default);
        Task<List<Chapter>> GetChaptersByIdsAsync(Guid novelId, List<Guid> ids, CancellationToken ct = default);
    }
}
