using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IUserProfileRepo : IBaseRepository<UserProfile>
    {
        Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Dictionary<Guid,(string UserName, Guid? AvatarId, string? AvatarFilePath)>> GetUserDictionaryByIdAsync(List<Guid> userIds, CancellationToken cancellationToken = default);
        Task<(List<UserProfile> Item, int TotalCount)> GetUsersPagingAsync(string? searchKeyWord , int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    }
}
