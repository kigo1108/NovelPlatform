using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.Connections;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class UserProfileRepository : BaseRepository<UserProfile>, IUserProfileRepo
    {
        public UserProfileRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        }


        public async Task<Dictionary<Guid, (string UserName, Guid? AvatarId, string? AvatarFilePath)>> GetUserDictionaryByIdAsync(List<Guid> userIds, CancellationToken cancellationToken)
        {
            var list = await _dbSet
        .Where(x => userIds.Contains(x.Id))
        .Select(x => new { x.Id, x.DisplayName, x.AvatarFileId, AvatarFilePath = x.AvatarFile.FilePath })
        .ToListAsync(cancellationToken);

            return list.ToDictionary(
                x => x.Id,
                x => (x.DisplayName, x.AvatarFileId, AvatarFilePath: x.AvatarFilePath)
            );
        }
    }
}
