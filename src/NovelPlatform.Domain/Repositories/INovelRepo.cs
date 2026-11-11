using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Domain.Repositories
{
    public interface INovelRepo : IBaseRepository<Novel>
    {
        Task<(List<Novel> Items, int TotalCount)> GetNovelsPagingAsync(int pageNumber, int pageSize, Guid? authorId,Guid? CreateBy, NovelType? type,  NovelStatus? status,bool? IsApproved, string? searchKeyword,Guid? genreId, NovelSortBy? sortBy, CancellationToken ct = default);
        Task<Novel?> GetNovelWithDetailsAsync(Guid id, CancellationToken ct = default);
        Task<Novel?> GetBySlugAsync(string slug, CancellationToken ct = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> IsUploader(Guid NovelId, Guid UserId, CancellationToken ct = default);
    }
}
