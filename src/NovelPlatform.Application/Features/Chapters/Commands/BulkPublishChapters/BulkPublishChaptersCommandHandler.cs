using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkPublishChapters
{
    public class BulkPublishChaptersCommandHandler : IRequestHandler<BulkPublishChaptersCommand, Result>
    {
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IChapterRepo _chapterRepo;
        private readonly INovelRepo _novelRepo;
        private readonly IJobSchedulerService _jobSchedulerService;

        public BulkPublishChaptersCommandHandler(
            ICurrentUserContext currentUserContext,
            IChapterRepo chapterRepo,
            INovelRepo novelRepo,
            IJobSchedulerService jobSchedulerService)
        {
            _currentUserContext = currentUserContext;
            _chapterRepo = chapterRepo;
            _novelRepo = novelRepo;
            _jobSchedulerService = jobSchedulerService;
        }

        public async Task<Result> Handle(BulkPublishChaptersCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var novel = await _novelRepo.GetByIdAsync(request.NovelId, cancellationToken);
            if (novel == null) return Result.Fail(new Error(ErrorCode.NovelNotFound, "không tìm thấy tiểu thuyết"));
            if (novel.CreatedBy != userId && novel.UploaderId != userId) return Result.Fail(new Error(ErrorCode.CantPublishChapter, "Người dùng không có quyền thực hiện hành động này"));
            var requestedIds = request.Items.Select(x => x.ChapterId).Distinct().ToList();
            var chapters = await _chapterRepo.GetChaptersByIdsAsync(request.NovelId,requestedIds, cancellationToken);
            if (chapters.Count != requestedIds.Count)
            {
                return Result.Fail(new Error(ErrorCode.ChapterNotFound, "Một số chương không tồn tại. Hoặc không thuộc trong tiểu thuyết"));
            }
            var now = DateTime.UtcNow;
            var chapterDict = chapters.ToDictionary(x => x.Id);
            var chaptersToPublishNow = new List<Chapter>();
            var chaptersToSchedule = new List<(Guid chapterId, DateTime scheduledDate)>();

            foreach (var item in request.Items)
            {
                if (!chapterDict.TryGetValue(item.ChapterId, out var chapter))
                {
                    continue;
                }
                if (item.ScheduledDate == null || item.ScheduledDate <= now)
                {
                    // Chỉ lọc những chương chưa xuất bản
                    if (chapter.Status != ChapterStatus.Published)
                    {
                        chapter.Status = ChapterStatus.Published;
                        chapter.PublishDate = now;

                        chaptersToPublishNow.Add(chapter);
                    }
                }
                else
                {
                    chaptersToSchedule.Add((chapter.Id, item.ScheduledDate.Value));
                    chapter.Status = ChapterStatus.Scheduled;
                    chapter.PublishDate = item.ScheduledDate.Value;
                }

            }

            foreach(var scheduledItem in chaptersToSchedule)
            {
                _jobSchedulerService.SchedulePublishChapterJob(scheduledItem.chapterId, scheduledItem.scheduledDate);
            }
            if (chaptersToPublishNow.Count > 0)
            {
                novel.IncrementChapterCount(chaptersToPublishNow.Count);

                var maxChapter = chaptersToPublishNow
                    .OrderByDescending(c => c.ChapterNumber)
                    .First();
                _jobSchedulerService.EnqueueSendChapterNotificationJob(maxChapter.Id,chaptersToPublishNow.Count); 
                if (maxChapter.ChapterNumber >= (novel.LatestChapterNumber ?? 0))
                {
                    novel.UpdateLatestChapter(maxChapter.Title, maxChapter.ChapterNumber,now);
                }
                _novelRepo.Update(novel, cancellationToken);

            }
            await _novelRepo.SaveChangesAsync(cancellationToken);

            return Result.Ok();
        }
    }
}
