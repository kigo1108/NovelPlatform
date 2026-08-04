using NovelPlatform.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IWalletTransactionRepo
    {
        Task<WalletTransaction?> GetByRefIdAsync(string refId, CancellationToken cancellationToken = default);
        Task AddAsync(WalletTransaction transaction, CancellationToken cancellationToken = default);
    }
}
