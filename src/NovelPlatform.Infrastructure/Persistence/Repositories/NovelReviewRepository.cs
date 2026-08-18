using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class NovelReviewRepository : BaseRepository<NovelReview>, INovelReviewRepo
    {

        public NovelReviewRepository(ApplicationDbContext context, CancellationToken ct = default) : base(context, ct)
        {
        }

        public async Task<(List<NovelReview> Items, int TotalCount)> GetPageNovelReviewByNovelAsync(Guid novelId, int pageIndex, int pageSize, CancellationToken ct = default)
        {
            var query = _context.Set<NovelReview>()
                .Include(x => x.NovelId)
                .Where(rv => rv.NovelId == novelId)
                .AsNoTracking();

            var totalCount = await query.CountAsync(ct);
            var items = await query.OrderByDescending(rv => rv.UpdatedDate)
                .Skip((pageIndex - 1)*pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
            return (items, totalCount);
        }

        public async Task<bool> NovelReviewExistsAsync(Guid novelId, Guid userId, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(r => r.NovelId == novelId && r.CreatedBy == userId, ct);
        }
    }
}

