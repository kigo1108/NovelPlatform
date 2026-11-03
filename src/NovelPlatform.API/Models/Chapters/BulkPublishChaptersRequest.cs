using System;
using System.Collections.Generic;

namespace NovelPlatform.API.Models.Chapters
{
    public class BulkPublishChaptersRequest
    {
        public List<BulkPublishChapterItemRequest> Items { get; set; } = [];
    }

    public class BulkPublishChapterItemRequest
    {
        public Guid ChapterId { get; set; }
        public DateTime? ScheduledDate { get; set; }
    }
}
