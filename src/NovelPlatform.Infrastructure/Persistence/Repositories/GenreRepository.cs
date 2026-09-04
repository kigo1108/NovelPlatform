using Amazon.Runtime;
using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class GenreRepository : BaseRepository<Genre>, IGenreRepo
    {
        public GenreRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<int> CountByIdAsync(List<Guid> ids, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .CountAsync(cancellationToken);
        }

        public async Task<List<Genre>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                 .AsNoTracking()
                 .OrderByDescending(x => x.CreatedDate)
                 .ToListAsync(cancellationToken);
        }
    }
}
