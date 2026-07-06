using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class Novel : FullAuditEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        public Guid AuthorId { get; set; }
        public User? Author { get; set; }

        public Guid? CoverFileId { get; set; }
        public FileStorage? CoverFile { get; set; }

        public int TotalViews { get; set; } = 0;
        public string Status { get; set; } = "Draft"; // Draft, Active, Completed
    }
}
