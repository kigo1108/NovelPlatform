using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class UserWallet : FullAuditEntity
    {
        public Guid UserId { get; set; }
        public decimal Balance { get; set; } = 0;
        public DateTime RowVersion { get; set; }
    }
}
