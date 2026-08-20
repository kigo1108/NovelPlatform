using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.IO.Pipes;

namespace NovelPlatform.Application.Features.Chapters.Commands.ScheduleChapter
{
    public record ScheduleChapterCommand(Guid ChapterId, DateTime ScheduledDate) : IRequest<Result>;

    public class ScheduleChapterCommandHandler : IRequestHandler<ScheduleChapterCommand, Result>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IJobSchedulerService _jobSchedulerService;

        public ScheduleChapterCommandHandler(IChapterRepo chapterRepo, ICurrentUserContext currentUserContext, IJobSchedulerService jobSchedulerService)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
            _jobSchedulerService = jobSchedulerService;
        }

        public async Task<Result> Handle(ScheduleChapterCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            
            if (chapter == null) return Result.Fail(new Error(ErrorCode.chapterNotFound, "chapter không tồn tại"));
            if (chapter.CreatedBy != userId) return Result.Fail(new Error(ErrorCode.CantPublishChapter, "bạn không có quyền công bố chương này"));
            
            chapter.Status = ChapterStatus.Scheduled;
            chapter.PublishDate = request.ScheduledDate;

            _jobSchedulerService.SchedulePublishChapterJob(request.ChapterId, request.ScheduledDate);
            
            await _chapterRepo.SaveChangesAsync(cancellationToken);
            
            return Result.Ok();
        }
    }
}
