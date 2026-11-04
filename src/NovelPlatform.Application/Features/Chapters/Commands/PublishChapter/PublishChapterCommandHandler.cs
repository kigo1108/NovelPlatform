using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.PublishChapter
{
    public class PublishChapterCommandHandler : IRequestHandler<PublishChapterCommand, Result>
    {
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IChapterRepo _chapterRepo;
        private readonly IJobSchedulerService _jobSchedulerService;
        private readonly INovelRepo _novelRepo;
        public PublishChapterCommandHandler(ICurrentUserContext currentUserContext, IChapterRepo chapterRepo, IJobSchedulerService jobSchedulerService, INovelRepo novelRepo)
        {
            _currentUserContext = currentUserContext;
            _chapterRepo = chapterRepo;
            _jobSchedulerService = jobSchedulerService;
            _novelRepo = novelRepo;
        }

        public async Task<Result> Handle(PublishChapterCommand request, CancellationToken cancellationToken)
        {
            
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            if (chapter == null) return Result.Fail(new Error(ErrorCode.ChapterNotFound, "chapter không tồn tại"));
            if (!request.IsSystemCall)
            {
                var userId = _currentUserContext.UserId;
                if (!userId.HasValue) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Bạn chưa đăng nhập"));
                if (chapter.CreatedBy != userId) return Result.Fail(new Error(ErrorCode.CantPublishChapter, "bạn không có quyền công bố chương này"));
            }
            else
            {
                if (chapter.Status != ChapterStatus.Scheduled)
                    return Result.Ok();
                if (chapter.PublishDate.HasValue && DateTime.UtcNow < chapter.PublishDate.Value.AddSeconds(-30)) 
                    return Result.Ok();
            }
            if (chapter.Status == ChapterStatus.Published) return Result.Fail(new Error(ErrorCode.CantPublishChapter, "Chương này đã được xuất bản rồi"));
            chapter.Status = ChapterStatus.Published;
            chapter.PublishDate = DateTime.UtcNow;
            var novel = await _novelRepo.GetByIdAsync(chapter.NovelId);
            if (novel == null) return Result.Fail(new Error(ErrorCode.NovelNotFound, "truyện không tồn tại"));
            novel.IncrementChapterCount();
            if (novel.LatestChapterNumber == null || chapter.ChapterNumber >= novel.LatestChapterNumber)
            {
                novel.UpdateLatestChapter(chapter.Title, chapter.ChapterNumber, DateTime.UtcNow);
            }
            await _chapterRepo.SaveChangesAsync(cancellationToken);
            _jobSchedulerService.EnqueueSendChapterNotificationJob(request.ChapterId);
            return Result.Ok();
        }
    }
}
