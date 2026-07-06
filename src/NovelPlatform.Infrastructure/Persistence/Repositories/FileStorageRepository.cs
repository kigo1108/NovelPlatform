using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class FileStorageRepository : BaseRepository<FileStorage>, IFileStorageRepo
    {
        private readonly ApplicationDbContext _dbContext;

        public FileStorageRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(List<FileStorage> Items, int TotalCount)> GetFilesPagingAsync(int pageNumber, int pageSize, FileCategory? category, CancellationToken ct = default)
        {
            var query = _dbContext.FileStorages.AsQueryable();

            if (category.HasValue)
            {
                query = query.Where(f => f.Category == category.Value);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(f => f.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<bool> IsFileExistsAsync(Guid fileId, CancellationToken ct = default)
        {
            return await _dbContext.FileStorages.AnyAsync(f => f.Id == fileId, ct);
        }
    }
}
