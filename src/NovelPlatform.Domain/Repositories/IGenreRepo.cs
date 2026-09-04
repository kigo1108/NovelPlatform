using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IGenreRepo : IBaseRepository<Genre>
    {
        Task<List<Genre>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<int> CountByIdAsync(List<Guid> ids, CancellationToken cancellationToken = default);
    }
}
