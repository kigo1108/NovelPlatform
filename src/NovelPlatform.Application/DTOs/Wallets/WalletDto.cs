using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.DTOs.Wallets
{
    public record WalletDto(
        Guid Id,
        Guid UserId,
        decimal Balance
    )
    {
        public static WalletDto MapToDto(UserWallet entity)
        {
            return new WalletDto(
                Id: entity.Id,
                UserId: entity.UserId,
                Balance: entity.Balance
            );
        }
    }
}
