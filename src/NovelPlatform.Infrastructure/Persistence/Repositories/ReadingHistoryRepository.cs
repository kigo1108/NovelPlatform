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
    public class ReadingHistoryRepository : BaseRepository<ReadingHistory>, IReadingHistoryRepo
    {
        public ReadingHistoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<ReadingHistory?> GetByUserAndNovelAsync(Guid userId, Guid novelId, CancellationToken ct = default)
        {
            return await _dbSet
                .Include(u => u.LastChapter)
                .FirstOrDefaultAsync(u => u.UserId == userId && u.NovelId == novelId, ct);
        }

        public async Task<(List<ReadingHistory> Items, int TotalCount)> GetPagedHistoryByUserAsync(Guid userId, int pageIndex, int pageSize, CancellationToken ct = default)
        {
            var query = _context.Set<ReadingHistory>()
                .Include(x => x.Novel)
                .Include(x => x.LastChapter)
                .Where(rh => rh.UserId == userId)
                .AsNoTracking();
            var totalCount = await query.CountAsync(ct);

            var items = await query.OrderByDescending(rh => rh.UpdatedDate)
                                   .Skip((pageIndex - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync(ct); 
            return (items, totalCount);
        }
    }
}
