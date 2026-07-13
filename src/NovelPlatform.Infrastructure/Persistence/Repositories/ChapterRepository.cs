using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;
using VinaHis.Infrastructure.Repositories;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class ChapterRepository : BaseRepository<Chapter>, IChapterRepo
    {
        public ChapterRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> IsChapterNumberExistsAsync(Guid novelId, int chapterNumber, CancellationToken ct = default)
        {
            var IsExists = await _dbSet.AnyAsync(x => x.NovelId == novelId && x.ChapterNumber == chapterNumber, ct);
            return IsExists;
        }
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(a => a.Id == id, cancellationToken);
        }


        public async Task<int> GetMaxChapterNumber(Guid novelId, CancellationToken ct)
        {
            var maxChapter = await _dbSet.Where(x => x.NovelId == novelId).MaxAsync(x => (int?)x.ChapterNumber);
            return maxChapter ?? 0 ;
        }

        public async Task<(List<Chapter> Items, int Total)> GetPageAsync(Guid novelId, string? keyword, int page, int pageSize, ChapterStatus? status, CancellationToken ct = default)
        {
            var q = _dbSet.AsNoTracking()
                .AsSplitQuery()
                .Where(x => x.NovelId == novelId);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                q = q.Where(x => EF.Functions.Like(x.Title, $"%{keyword}%"));
            }
            if (status.HasValue)
            {
                q = q.Where(x => x.Status == status.Value);
            }
            var total = await q.CountAsync(ct).ConfigureAwait(false);
            var items= await q.OrderBy(x => x.ChapterNumber).ApplyPaging(page, pageSize).ToListAsync(ct).ConfigureAwait(false) ;
            return (items, total);
        }
    }
}
