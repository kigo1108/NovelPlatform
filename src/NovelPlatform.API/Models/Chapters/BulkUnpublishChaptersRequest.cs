using System;
using System.Collections.Generic;

namespace NovelPlatform.API.Models.Chapters
{
    public class BulkUnpublishChaptersRequest
    {
        public List<Guid> ChapterIds { get; set; } = [];
    }
}
