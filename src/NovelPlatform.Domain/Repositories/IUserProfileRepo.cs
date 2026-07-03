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
    }
}
