using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkUnpublishChapters
{
    public class BulkUnpublishChaptersCommandHandler : IRequestHandler<BulkUnpublishChaptersCommand, Result>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly INovelRepo _novelRepo;

        public BulkUnpublishChaptersCommandHandler(
            IChapterRepo chapterRepo,
            ICurrentUserContext currentUserContext,
            INovelRepo novelRepo)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
            _novelRepo = novelRepo;
        }

        public async Task<Result> Handle(BulkUnpublishChaptersCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var novel = await _novelRepo.GetByIdAsync(request.NovelId, cancellationToken);
            if (novel == null) return Result.Fail(new Error(ErrorCode.NovelNotFound, "không tìm thấy tiểu thuyết"));
            if (novel.CreatedBy != userId && novel.UploaderId != userId) return Result.Fail(new Error(ErrorCode.CantUpdateChapter, "Người dùng không có quyền thực hiện hành động này"));
            var requestedIds = request.ChapterIds.Distinct().ToList();
            var chapters = await _chapterRepo.GetChaptersByIdsAsync(request.NovelId, requestedIds, cancellationToken);
            if (chapters.Count != requestedIds.Count)
            {
                return Result.Fail(new Error(ErrorCode.ChapterNotFound, "Một số chương không tồn tại. Hoặc không thuộc trong tiểu thuyết"));
            }
            var publishedCount = chapters.Count(c => c.Status == ChapterStatus.Published);
            if (publishedCount > 0)
            {
                novel.DecrementChapterCount(publishedCount);
            }
            bool wasLatest = chapters.Any(c => c.ChapterNumber == novel.LatestChapterNumber);
            if (wasLatest)
            {
                var newLatest = await _chapterRepo.GetLatestPublishedChapterAsync(request.NovelId, requestedIds, cancellationToken);
                if (newLatest == null)
                {
                    novel.UpdateLatestChapter("", 0, novel.CreatedDate);
                }
                else
                {
                    novel.UpdateLatestChapter(newLatest.Title, newLatest.ChapterNumber, newLatest.PublishDate ?? DateTime.UtcNow);
                }
            }
            _novelRepo.Update(novel, cancellationToken);
            foreach (var chapter in chapters)
            {
                chapter.Status = ChapterStatus.Draft;
                chapter.PublishDate = null;
            }
            await _novelRepo.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
        
    }
}
