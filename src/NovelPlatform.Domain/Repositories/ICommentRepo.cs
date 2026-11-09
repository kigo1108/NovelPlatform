using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface ICommentRepo : IBaseRepository<Comment>
    {
        Task<(List<Comment> Items, int TotalCount)> GetRootCommentsPagingAsync(Guid novelId, Guid? chapterId, int page, int pageSize, CancellationToken ct = default);
        Task<bool> ParentCommentExistsAsync(Guid parentCommentId,Guid novelId, Guid? ChapterId, CancellationToken ct = default);
        Task<Comment?> GetParentCommentAsync(Guid parentCommentId, Guid novelId, Guid? chapterId, CancellationToken ct = default);
    }
}
