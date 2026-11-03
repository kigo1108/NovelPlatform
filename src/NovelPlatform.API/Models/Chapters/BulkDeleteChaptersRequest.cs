using System;
using System.Collections.Generic;

namespace NovelPlatform.API.Models.Chapters
{
    public class BulkDeleteChaptersRequest
    {
        public List<Guid> ChapterIds { get; set; } = [];
    }
}
