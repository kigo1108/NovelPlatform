using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class AuthorRepository : BaseRepository<Author>, IAuthorRepo
    {
        public AuthorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<bool> IsAuthorApprovedAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(a => a.Id == id && a.Status == AuthorStatus.Approved, cancellationToken);
        }

        public async Task<(IEnumerable<Author> Items, int TotalCount)> GetAuthorsPagingAsync(int pageNumber, int pageSize, string? searchKeyword, AuthorStatus? status, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                query = query.Where(a => a.Name.Contains(searchKeyword));
            }

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(a => a.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }
    }
}
