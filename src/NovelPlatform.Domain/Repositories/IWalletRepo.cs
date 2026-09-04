using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Domain.Repositories
{
    public interface IWalletRepo : IBaseRepository<UserWallet>
    {
        Task<UserWallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
