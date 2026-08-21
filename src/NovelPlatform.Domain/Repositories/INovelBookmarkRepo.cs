using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface INovelBookmarkRepo : IBaseRepository<NovelBookmark>
    {
        Task<NovelBookmark?> GetByUserAndNovelAsync(Guid userId, Guid novelId, CancellationToken cancellationToken = default);
        Task<(List<(NovelBookmark Bookmark, Novel Novel)> Items, int TotalCount)> GetMyBookmarksAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);
        Task<List<Guid>> GetFollowerIdsAsync(Guid novelId, CancellationToken cancellationToken = default);
    }
}
