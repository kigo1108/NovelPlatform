using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class NovelBookmark : FullAuditEntity
    {
        public Guid UserId { get; set; }
        public Guid NovelId { get; set; }
        public Novel Novel { get; set; } = null!;
        public bool ReceiveNotification { get; set; } = true;
    }
}
