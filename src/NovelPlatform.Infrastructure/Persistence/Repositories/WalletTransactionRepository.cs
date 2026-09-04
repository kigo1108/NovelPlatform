using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class WalletTransactionRepository : BaseRepository<WalletTransaction>, IWalletTransactionRepo
    {
        public WalletTransactionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<WalletTransaction?> GetByRefIdAsync(string refId, CancellationToken cancellationToken = default)
        {
            return await _context.WalletTransactions.FirstOrDefaultAsync(t => t.RefId == refId, cancellationToken);
        }

        public async Task<(List<WalletTransaction> Items, int Total)> GetPageAsync(Guid walletId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.AsNoTracking().Where(x => x.WalletId == walletId);
            var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
            var items = await query.OrderByDescending(x => x.CreatedDate)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync(cancellationToken)
                                   .ConfigureAwait(false);
            return (items, total);
        }
    }
}
