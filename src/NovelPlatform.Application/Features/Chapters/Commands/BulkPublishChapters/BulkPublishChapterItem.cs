using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkPublishChapters
{
    public record BulkPublishChapterItem(Guid ChapterId, DateTime? ScheduledDate);
}
