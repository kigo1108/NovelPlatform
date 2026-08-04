using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class WalletRepository : IWalletRepo
    {
        private readonly ApplicationDbContext _context;

        public WalletRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserWallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserWallets.FirstOrDefaultAsync(w => w.UserId == userId, cancellationToken);
        }

        public async Task AddAsync(UserWallet wallet, CancellationToken cancellationToken = default)
        {
            await _context.UserWallets.AddAsync(wallet, cancellationToken);
        }

        public Task UpdateAsync(UserWallet wallet, CancellationToken cancellationToken = default)
        {
            _context.UserWallets.Update(wallet);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
