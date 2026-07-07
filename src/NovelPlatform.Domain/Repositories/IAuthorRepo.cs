using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IAuthorRepo : IBaseRepository<Author>
    {
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> IsAuthorApprovedAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Author> Items, int TotalCount)> GetAuthorsPagingAsync(int pageNumber, int pageSize, string? searchKeyword,AuthorStatus? status, CancellationToken cancellationToken = default);
    }
}
