using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IFileStorageRepo : IBaseRepository<FileStorage>
    {
        Task<(List<FileStorage> Items, int TotalCount)> GetFilesPagingAsync(int pageNumber, int pageSize, FileCategory? category, CancellationToken ct = default);
        Task<bool> IsFileExistsAsync(Guid fileId, CancellationToken ct = default);

    }
}
