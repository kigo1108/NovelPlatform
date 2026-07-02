using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class Novel : FullAuditEntity
    {
        public string Title { get; set; } = string.Empty;
        public Guid AuthorId { get; set; }
        public int TotalViews { get; set; } = 0;
        public string Status { get; set; } = "Draft"; // Draft, Active, Completed
    }
}
