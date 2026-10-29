using Hangfire;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Application.Jobs;
using System;

namespace NovelPlatform.Infrastructure.Services
{
    public class JobSchedulerService : IJobSchedulerService
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public JobSchedulerService(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public string SchedulePublishChapterJob(Guid chapterId, DateTime scheduledDate)
        {
            return _backgroundJobClient.Schedule<IPublishChapterJob>(
                job => job.ExecuteAsync(chapterId), 
                scheduledDate
            );
        }

        public void EnqueueSendChapterNotificationJob(Guid chapterId)
        {
            _backgroundJobClient.Enqueue<ISendChapterNotificationJob>(
                job => job.ExecuteAsync(chapterId)
            );
        }

        public void EnqueueSendNovelCreatedNotificationJob(Guid novelId)
        {
            _backgroundJobClient.Enqueue<ISendNovelCreatedNotificationJob>(
                job => job.ExecuteAsync(novelId)
            );
        }
    }
}
