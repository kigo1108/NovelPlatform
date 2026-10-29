using System;

namespace NovelPlatform.Application.Interfaces
{
    public interface IJobSchedulerService
    {
        string SchedulePublishChapterJob(Guid chapterId, DateTime scheduledDate);
        void EnqueueSendChapterNotificationJob(Guid chapterId);
        void EnqueueSendNovelCreatedNotificationJob(Guid novelId);
    }
}
