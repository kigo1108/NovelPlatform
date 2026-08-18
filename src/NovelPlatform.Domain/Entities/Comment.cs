using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Domain.Entities
{
    public class Comment : FullAuditEntity
    {
        public Guid NovelId { get; set; }
        public Novel? Novel { get; set; }

        public Guid? ChapterId { get; set; }
        public Chapter? Chapter { get; set; }

        public string Content { get; set; } = string.Empty;

        public Guid? ParentId { get; set; }
        public Comment? Parent { get; set; }

        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
