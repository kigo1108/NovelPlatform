using NovelPlatform.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace NovelPlatform.Domain.Repositories
{
    public interface IWalletTransactionRepo : IBaseRepository<WalletTransaction>
    {
        Task<WalletTransaction?> GetByRefIdAsync(string refId, CancellationToken cancellationToken = default);
        Task<(List<WalletTransaction> Items, int Total)> GetPageAsync(Guid walletId, int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
