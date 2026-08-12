using System;

namespace NovelPlatform.Application.Interfaces
{
    public interface IJobSchedulerService
    {
        string SchedulePublishChapterJob(Guid chapterId, DateTime scheduledDate);
    }
}
