using System;

namespace NovelPlatform.Application.Interfaces
{
    public interface IJobSchedulerService
    {
        string SchedulePublishChapterJob(Guid chapterId, DateTime scheduledDate);
        void EnqueueSendChapterNotificationJob(Guid chapterId, int chapterCount = 1);
        void EnqueueSendNovelCreatedNotificationJob(Guid novelId);
    }
}
