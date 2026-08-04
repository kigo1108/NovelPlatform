using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Domain.Repositories
{
    public interface IWalletRepo
    {
        Task<UserWallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task AddAsync(UserWallet wallet, CancellationToken cancellationToken = default);
        Task UpdateAsync(UserWallet wallet, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
