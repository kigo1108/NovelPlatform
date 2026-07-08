using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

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
    }
}
