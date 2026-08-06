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
        public GetChapterContentQueryHandler(IChapterRepo chapterRepo, ICacheService cacheService, IStorageService storageService)
        {
            _cacheService = cacheService;
            _chapterRepo = chapterRepo;
            _storageService = storageService;
        }

        public async Task<Result<string>> Handle(GetChapterContentQuery request, CancellationToken cancellationToken)
        {
            var cacheKey = $"chapter:content:{request.ChapterId}";
            var chapterContent =await _cacheService.GetAsync(cacheKey);
            if (!string.IsNullOrEmpty(chapterContent))
            {
                return Result<string>.Ok(chapterContent);
            }
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId);
            if (chapter == null) return Result<string>.Fail(new Error(ErrorCode.chapterNotFound, "Chapter không tồn tại"));
            var content = await _storageService.GetContentAsync(chapter.StorageUrl);
            await _cacheService.SetAsync(cacheKey, content, TimeSpan.FromHours(2));

            var key = $"chapter:views:{request.ChapterId}";
            await _cacheService.IncrementAsync(key);


            return Result<string>.Ok(content);
        }
    }
}
