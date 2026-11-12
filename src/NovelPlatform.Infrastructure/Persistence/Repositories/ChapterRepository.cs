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
            return maxChapter ?? 0;
        }

        public async Task<(List<Chapter> Items, int Total)> GetPageAsync(Guid? userId, Guid novelId, string? keyword, int page, int pageSize, ChapterStatus? status, bool isAscending, CancellationToken ct = default)
        {
            var q = _dbSet.AsNoTracking()
                .Where(x => x.NovelId == novelId);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                q = q.Where(x => EF.Functions.Like(x.Title, $"%{keyword}%"));
            }
            q = q.Where(x =>
            (userId.HasValue && x.Novel!.CreatedBy == userId.Value && (!status.HasValue || x.Status == status.Value)) || (x.Status == ChapterStatus.Published));
            var total = await q.CountAsync(ct).ConfigureAwait(false);
            var oderedQuery = isAscending ? q.OrderBy(x => x.ChapterNumber) : q.OrderByDescending(x => x.ChapterNumber);
            var items = await oderedQuery.ApplyPaging(page, pageSize).ToListAsync(ct).ConfigureAwait(false);
            return (items, total);
        }

        public async Task<Chapter?> GetChapterForReadAsync(Guid chapterId, Guid? userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AsNoTracking()
                .Where(c => c.Id == chapterId)
                .Where(c =>
                (c.Status == ChapterStatus.Published) || (userId.HasValue && c.CreatedBy == userId.Value))
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Chapter?> GetChapterWithNovelAsync(Guid chapterId, CancellationToken ct = default)
        {
            return await _dbSet.Include(c => c.Novel).FirstOrDefaultAsync(c => c.Id == chapterId, ct);
        }

        public async Task<Chapter?> GetLatestPublishedChapterAsync(Guid NovelId,List<Guid>? excludedIds = null, CancellationToken cancellationToken = default)
        {
            var baseQuery = _dbSet.AsNoTracking()
        .Where(c => c.NovelId == NovelId)
        .Where(c => c.Status == ChapterStatus.Published);

            if (excludedIds == null || !excludedIds.Any())
            {
                return await baseQuery
                    .OrderByDescending(c => c.ChapterNumber)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var excludedSet = excludedIds.ToHashSet();

            var publishedChapters = await baseQuery
                .OrderByDescending(c => c.ChapterNumber)
                .ToListAsync(cancellationToken);

            return publishedChapters.FirstOrDefault(c => !excludedSet.Contains(c.Id));
        }

        public async Task<(Guid? PreviousId, Guid? NextId)> GetChapterNavigationAsync(Guid novelId, int currentChapterNumber, CancellationToken ct = default)
        {
            var previousId = await _dbSet.AsNoTracking()
                .Where(c => c.NovelId == novelId && c.Status == ChapterStatus.Published && c.ChapterNumber < currentChapterNumber)
                .OrderByDescending(c => c.ChapterNumber)
                .Select(c => (Guid?)c.Id)
                .FirstOrDefaultAsync(ct);
            var nextId = await _dbSet.AsNoTracking()
                .Where(c => c.NovelId == novelId && c.Status == ChapterStatus.Published && c.ChapterNumber > currentChapterNumber)
                .OrderBy(c => c.ChapterNumber)
                .Select(c => (Guid?)c.Id)
                .FirstOrDefaultAsync(ct);
            return (previousId, nextId);
        }

        public async Task<List<Chapter>> GetChaptersByIdsAsync(Guid novelId, List<Guid> ids, CancellationToken ct = default)
        {
            var results = new List<Chapter>();
            if (ids == null || ids.Count == 0) return results;

            foreach (var chunk in ids.Chunk(1000))
            {
                // Biến mảng Guid thành chuỗi: 'id1','id2','id3'
                var inClause = string.Join(",", chunk.Select(id => $"'{id}'"));

                // Gọi thẳng câu SQL chuẩn của MySQL, bỏ qua lỗi dịch .Contains() của thư viện Oracle
                var sql = $"SELECT * FROM `chapters` WHERE `NovelId` = '{novelId}' AND `Id` IN ({inClause})";

                var list = await _dbSet
                    .FromSqlRaw(sql)
                    .ToListAsync(ct);

                results.AddRange(list);
            }

            return results;
        }
    }
}
