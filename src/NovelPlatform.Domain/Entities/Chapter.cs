using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class Chapter : FullAuditEntity
    {
        public Guid NovelId { get; set; }
        public int ChapterNumber { get; set; }
        public string StorageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
    }
}
