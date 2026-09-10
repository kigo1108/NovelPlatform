using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.DeleteChapter
{
    public class DeleteChapterCommandHandler : IRequestHandler<DeleteChapterCommand, Result>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly INovelRepo _novelRepo;

        public DeleteChapterCommandHandler(
            IChapterRepo chapterRepo,
            ICurrentUserContext currentUserContext,
            INovelRepo novelRepo)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
            _novelRepo = novelRepo;
        }

        public async Task<Result> Handle(DeleteChapterCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            if (chapter == null) return Result.Fail(new Error(ErrorCode.ChapterNotFound, "chapter không tồn tại"));
            
            if (chapter.CreatedBy != userId) return Result.Fail(new Error(ErrorCode.CantDeleteChapter, "bạn không có quyền xóa chương này"));
            
            if (chapter.Status == ChapterStatus.Published)
            {
                var novel = await _novelRepo.GetByIdAsync(chapter.NovelId);
                if (novel == null) return Result.Fail(new Error(ErrorCode.NovelNotFound, "truyện không tồn tại"));
                novel.DecrementChapterCount();
                if (chapter.ChapterNumber == novel.LatestChapterNumber)
                {
                    var newLatest = await _chapterRepo.GetLatestPublishedChapterAsync(novel.Id);
                    if (newLatest == null)
                    {
                        novel.UpdateLatestChapter("", 0,DateTime.UtcNow);
                    }
                    else
                    {
                        novel.UpdateLatestChapter(newLatest.Title,newLatest.ChapterNumber, DateTime.UtcNow);
                    }
                }
            }
            
            chapter.IsDeleted = true;
            await _chapterRepo.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}
