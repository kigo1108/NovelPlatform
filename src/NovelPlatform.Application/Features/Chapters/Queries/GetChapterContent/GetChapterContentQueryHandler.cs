using MediatR;
using Microsoft.VisualBasic;
using NovelPlatform.Application.Features.ReadingHistories.Commands.SaveReadingHistory;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChapterContent
{
    public class GetChapterContentQueryHandler : IRequestHandler<GetChapterContentQuery, Result<string>>
    {
        private readonly ICacheService _cacheService;
        private readonly IChapterRepo _chapterRepo;
        private readonly IStorageService _storageService;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IChapterPurchaseRepo _purchaseRepo;
        private readonly IMediator _mediator;
        public GetChapterContentQueryHandler(IChapterRepo chapterRepo, ICacheService cacheService, IStorageService storageService, ICurrentUserContext currentUserContext, IChapterPurchaseRepo purchaseRepo,
            IMediator mediator)
        {
            _cacheService = cacheService;
            _chapterRepo = chapterRepo;
            _storageService = storageService;
            _currentUserContext = currentUserContext;
            _purchaseRepo = purchaseRepo;
            _mediator = mediator;
        }

        public async Task<Result<string>> Handle(GetChapterContentQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserContext.UserId;
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            if (chapter == null) return Result<string>.Fail(new Error(ErrorCode.ChapterNotFound, "Chapter không tồn tại"));
            bool isAuthor = currentUserId.HasValue && chapter.CreatedBy == currentUserId.Value;
            if (chapter.Status != ChapterStatus.Published)
            {
                if (!isAuthor) return Result<String>.Fail(new Error(ErrorCode.CantReadChapter, "Chương này chỉ tác giả mới có quyền xem"));
            }
            var chapterPrice = chapter.Price;
            
            if (!isAuthor && chapterPrice > 0)
            {
                if (currentUserId == null) return Result<string>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Bạn chưa đăng nhập"));
                var purchase = await _purchaseRepo.GetPurchaseAsync(currentUserId.Value, request.ChapterId, cancellationToken);
                if (purchase == null) return Result<string>.Fail(new Error(ErrorCode.ChapterNotPurchased, "Bạn chưa mua chapter này"));
            }
            var cacheKey = $"chapter:content:{request.ChapterId}";
            var chapterContent = await _cacheService.GetAsync(cacheKey);
            var key = $"chapter:views:{request.ChapterId}";
            if (currentUserId.HasValue)
            {
                await _mediator.Send(new SaveReadingHistoryCommand(currentUserId.Value, chapter.NovelId, request.ChapterId, chapter.ChapterNumber));
            }
            if (!string.IsNullOrEmpty(chapterContent))
            {
                await _cacheService.IncrementAsync(key);
                return Result<string>.Ok(chapterContent);
            }
            var content = await _storageService.GetContentAsync(chapter.StorageUrl);
            await _cacheService.SetAsync(cacheKey, content, TimeSpan.FromHours(2));

            await _cacheService.IncrementAsync(key);


            return Result<string>.Ok(content);
        }
    }
}
