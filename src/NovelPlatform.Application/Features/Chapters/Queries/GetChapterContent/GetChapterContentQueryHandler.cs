using MediatR;
using Microsoft.VisualBasic;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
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
        public GetChapterContentQueryHandler(IChapterRepo chapterRepo, ICacheService cacheService, IStorageService storageService, ICurrentUserContext currentUserContext, IChapterPurchaseRepo purchaseRepo)
        {
            _cacheService = cacheService;
            _chapterRepo = chapterRepo;
            _storageService = storageService;
            _currentUserContext = currentUserContext;
            _purchaseRepo = purchaseRepo;
        }

        public async Task<Result<string>> Handle(GetChapterContentQuery request, CancellationToken cancellationToken)
        {
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            if (chapter == null) return Result<string>.Fail(new Error(ErrorCode.chapterNotFound, "Chapter không tồn tại"));
            var chapterPrice = chapter.Price;
            if (chapterPrice > 0)
            {
                var currentUserId = _currentUserContext.UserId;
                if (currentUserId == null) return Result<string>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Bạn chưa đăng nhập"));
                var purchase = await _purchaseRepo.GetPurchaseAsync(currentUserId.Value, request.ChapterId, cancellationToken);
                if (purchase == null) return Result<string>.Fail(new Error(ErrorCode.ChapterNotPurchased, "Bạn chưa mua chapter này"));
            }
            var cacheKey = $"chapter:content:{request.ChapterId}";
            var chapterContent = await _cacheService.GetAsync(cacheKey);
            var key = $"chapter:views:{request.ChapterId}";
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
