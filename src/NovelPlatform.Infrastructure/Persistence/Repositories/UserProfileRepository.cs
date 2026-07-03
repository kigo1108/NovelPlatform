using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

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
    }
}
