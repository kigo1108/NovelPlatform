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
    public class CommentRepository : BaseRepository<Comment>, ICommentRepo
    {
        public CommentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(List<Comment> Items, int TotalCount)> GetRootCommentsPagingAsync(Guid novelId, Guid? chapterId, int page, int pageSize, CancellationToken ct = default)
        {
            var query = _context.Set<Comment>()
                .Include(c => c.Replies)
                .Where(c => c.NovelId == novelId && c.ChapterId == chapterId && c.ParentId == null)
                .AsNoTracking();

            var totalCount = await query.CountAsync(ct);
            var items = await query.OrderByDescending(c => c.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<bool> ParentCommentExistsAsync(Guid parentCommentId, Guid novelId, Guid? ChapterId, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(c => c.Id == parentCommentId && c.NovelId == novelId && c.ChapterId == ChapterId && c.ParentId == null, ct);
        }

        public async Task<Comment?> GetParentCommentAsync(Guid parentCommentId, Guid novelId, Guid? chapterId, CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(c => c.Id == parentCommentId && c.NovelId == novelId && c.ChapterId == chapterId, ct);
        }
    }
}
