using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;


namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class ChapterPurchaseRepository : IChapterPurchaseRepo
    {
        private readonly ApplicationDbContext _context;

        public ChapterPurchaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ChapterPurchase?> GetPurchaseAsync(Guid userId, Guid chapterId, CancellationToken cancellationToken = default)
        {
            return await _context.ChapterPurchases.FirstOrDefaultAsync(p => p.UserId == userId && p.ChapterId == chapterId, cancellationToken);
        }

        public async Task AddAsync(ChapterPurchase purchase, CancellationToken cancellationToken = default)
        {
            await _context.ChapterPurchases.AddAsync(purchase, cancellationToken);
        }

        public async Task<HashSet<Guid>> GetPurchasedChapterIdsAsync(Guid userId, Guid novelId, CancellationToken cancellationToken = default)
        {
            var ids = await _context.ChapterPurchases
                .Where(p => p.UserId == userId && p.Chapter.NovelId == novelId)
                .Select(p => p.ChapterId)
                .ToListAsync(cancellationToken);

            return ids.ToHashSet();
        }
    }
}
