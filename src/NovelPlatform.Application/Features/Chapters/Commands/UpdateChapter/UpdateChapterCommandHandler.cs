using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.UpdateChapter
{
    public class UpdateChapterCommandHandler : IRequestHandler<UpdateChapterCommand, Result<ChapterDto>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IStorageService _storageService;
        private readonly ICacheService _cacheService;
        public UpdateChapterCommandHandler(IChapterRepo chapterRepo, INovelRepo novelRepo, ICurrentUserContext currentUserContext, IStorageService storageService, ICacheService cacheService)
        {
            _chapterRepo = chapterRepo;
            _novelRepo = novelRepo;
            _currentUserContext = currentUserContext;
            _storageService = storageService;
            _cacheService = cacheService;
        }

        public async Task<Result<ChapterDto>> Handle(UpdateChapterCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<ChapterDto>.Fail(new Error(ErrorCode.UnAuthorized, "Bạn cần đăng nhập để thực hiện chức năng này."));
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId, cancellationToken);
            if (chapter == null) return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterNotFound, "Chương truyện không tồn tại."));
            if (chapter.NovelId != request.NovelId) return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterNotFound, "Truyện này không tồn tại chương này"));
            var isAuthor = await _novelRepo.IsUploader(request.NovelId, userId.Value, cancellationToken);
            bool isAdmin = _currentUserContext.HasPermission("novel.manage");
            if (!isAuthor && !isAdmin) return Result<ChapterDto>.Fail(new Error(ErrorCode.CantUpdateChapter, "Bạn không có quyền chỉnh sửa chương truyện này."));
            
            chapter.Title = request.Title;
            chapter.Price = request.Price;

            if (request.Content != null)
            {
                chapter.WordCount = request.Content.Length;

                var objectName = $"chapters/{request.NovelId}/{chapter.Id}.txt";
                await _storageService.UploadContentAsync(objectName, request.Content);
            }

            _chapterRepo.Update(chapter);
            await _chapterRepo.SaveChangesAsync(cancellationToken);

            var cacheKey = $"chapter:content:{request.ChapterId}";
            await _cacheService.RemoveAsync(cacheKey, cancellationToken);

            return Result<ChapterDto>.Ok(ChapterDto.MapToDto(chapter));
        }
    }
}
