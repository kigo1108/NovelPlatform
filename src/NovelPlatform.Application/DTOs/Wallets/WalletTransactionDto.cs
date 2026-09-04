using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.DTOs.Wallets
{
    public record WalletTransactionDto(
        Guid Id,
        decimal Amount,
        string Type,
        string? RefId,
        DateTime CreatedDate
    )
    {
        public static WalletTransactionDto MapToDto(WalletTransaction entity)
        {
            return new WalletTransactionDto(
                Id: entity.Id,
                Amount: entity.Amount,
                Type: entity.Type,
                RefId: entity.RefId,
                CreatedDate: entity.CreatedDate
            );
        }
    }
}
