using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.PublishChapter
{
    public class PublishChapterCommandHandler : IRequestHandler<PublishChapterCommand, Result>
    {
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IChapterRepo _chapterRepo;
        public PublishChapterCommandHandler(ICurrentUserContext currentUserContext, IChapterRepo chapterRepo)
        {
            _currentUserContext = currentUserContext;
            _chapterRepo = chapterRepo;
        }
        public async Task<Result> Handle(PublishChapterCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            if (chapter == null) return Result.Fail(new Error(ErrorCode.chapterNotFound, "chapter không tồn tại"));
            if (chapter.CreatedBy != userId) return Result.Fail(new Error(ErrorCode.CantPublishChapter, "bạn không có quyền công bố chương này"));
            chapter.Status = ChapterStatus.Published;
            await _chapterRepo.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}
