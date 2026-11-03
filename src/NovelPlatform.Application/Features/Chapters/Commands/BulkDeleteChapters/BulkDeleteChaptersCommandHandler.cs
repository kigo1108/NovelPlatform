using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkDeleteChapters
{
    public class BulkDeleteChaptersCommandHandler : IRequestHandler<BulkDeleteChaptersCommand, Result>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly INovelRepo _novelRepo;

        public BulkDeleteChaptersCommandHandler(
            IChapterRepo chapterRepo,
            ICurrentUserContext currentUserContext,
            INovelRepo novelRepo)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
            _novelRepo = novelRepo;
        }

        public async Task<Result> Handle(BulkDeleteChaptersCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var novel = await _novelRepo.GetByIdAsync(request.NovelId, cancellationToken);
            if (novel == null) return Result.Fail(new Error(ErrorCode.NovelNotFound, "không tìm thấy tiểu thuyết"));
            if (novel.CreatedBy != userId && novel.UploaderId != userId) return Result.Fail(new Error(ErrorCode.CantDeleteChapter, "Người dùng không có quyền thực hiện hành động này"));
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
            bool isDeletingLatest = chapters.Any(c => c.ChapterNumber == novel.LatestChapterNumber);

            if (isDeletingLatest)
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
            foreach (var chapter in chapters)
            {
                chapter.IsDeleted = true;
            }
            _novelRepo.Update(novel, cancellationToken);
            await _novelRepo.SaveChangesAsync(cancellationToken);
            return Result.Ok();


        }
    }
}