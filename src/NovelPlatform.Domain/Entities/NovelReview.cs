using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class NovelReview : FullAuditEntity
    {
        public Guid NovelId { get; set; }
        public Novel? Novel { get; set; }

        public int Rating { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
