using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class ReadingHistory : FullAuditEntity
    {
        public Guid UserId { get; set; }
        public Guid NovelId { get; set; }
        public Novel? Novel { get; set; }
        public Guid LastChapterId { get; set; }
        public Chapter? LastChapter { get; set; }
    }
}
