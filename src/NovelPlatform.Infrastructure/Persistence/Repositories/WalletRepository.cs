using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class WalletRepository : BaseRepository<UserWallet>, IWalletRepo
    {
        public WalletRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<UserWallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserWallets.FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);
        }
    }
}
