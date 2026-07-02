using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class WalletTransaction : FullAuditEntity
    {
        public Guid WalletId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty; // Deposit, Payment, Refund
        public string RefId { get; set; } = string.Empty; // Mã tham chiếu (VNPay TxnRef, v.v.)
    }
}
