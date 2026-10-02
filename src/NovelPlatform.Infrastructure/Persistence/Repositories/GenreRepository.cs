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
            var allGenreIds = await _dbSet.AsNoTracking().Select(x => x.Id).ToListAsync(cancellationToken);
            return ids.Count(id => allGenreIds.Contains(id));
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

