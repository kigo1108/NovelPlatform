using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class WalletTransactionRepository : IWalletTransactionRepo
    {
        private readonly ApplicationDbContext _context;

        public WalletTransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WalletTransaction?> GetByRefIdAsync(string refId, CancellationToken cancellationToken = default)
        {
            return await _context.WalletTransactions.FirstOrDefaultAsync(t => t.RefId == refId, cancellationToken);
        }

        public async Task AddAsync(WalletTransaction transaction, CancellationToken cancellationToken = default)
        {
            await _context.WalletTransactions.AddAsync(transaction, cancellationToken);
        }
    }
}
