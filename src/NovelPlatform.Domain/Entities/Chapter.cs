using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class Chapter : FullAuditEntity
      {
        public Guid NovelId { get; set; }
        public Novel? Novel { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ChapterNumber { get; set; }
        public string StorageUrl { get; set; } = string.Empty;
        public int WordCount { get; set; } = 0;
        public ChapterStatus Status { get; set; } = ChapterStatus.Draft;
        public int Views { get; set; } = 0;
        public decimal Price { get; set; } = 0;
        public DateTime? PublishDate { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    }
}
