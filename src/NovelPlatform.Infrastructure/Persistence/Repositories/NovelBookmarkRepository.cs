using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class NovelBookmarkRepository : BaseRepository<NovelBookmark>, INovelBookmarkRepo
    {
        public NovelBookmarkRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<NovelBookmark?> GetByUserAndNovelAsync(Guid userId, Guid novelId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(b => b.UserId == userId && b.NovelId == novelId, cancellationToken);
        }

        public async Task<List<Guid>> GetFollowerIdsAsync(Guid novelId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AsNoTracking().Where(b => b.NovelId == novelId && b.ReceiveNotification == true).Select(b => b.UserId).ToListAsync(cancellationToken);
        }

        async Task<(List<(NovelBookmark Bookmark, Novel Novel)> Items, int TotalCount)> INovelBookmarkRepo.GetMyBookmarksAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _dbSet.AsNoTracking().Where(b => b.UserId == userId);
            var totalCount = await query.CountAsync(cancellationToken);
            if (totalCount == 0)
                return (new List<(NovelBookmark, Novel)>(), 0);
            
            var items = await query
                .OrderByDescending(b => b.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(b => b.Novel)
                .ThenInclude(n => n.CoverFile)
                .Select(b => new
                {
                    Bookmark = b,
                    Novel = b.Novel
                }).ToListAsync(cancellationToken);
                
            var resultItems = items.Select(x => (x.Bookmark, x.Novel)).ToList();
            return (resultItems, totalCount);
        }
    }
}
