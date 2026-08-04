using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Chapters.Commands.CreateChapter
{
    public class CreateChapterCommandHandler : IRequestHandler<CreateChapterCommand, Result<ChapterDto>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly INovelRepo _novelRepo;
        private readonly IStorageService _storageService;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateChapterCommandHandler(IChapterRepo chapterRepo,
            INovelRepo novelRepo,
            IStorageService storageService,
            ICurrentUserContext currentUserContext)
        {
            _chapterRepo = chapterRepo;
            _novelRepo = novelRepo;
            _storageService = storageService;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<ChapterDto>> Handle(CreateChapterCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetNovelWithDetailsAsync(request.NovelId, ct);
            if (novel == null) return Result<ChapterDto>.Fail(new Error(ErrorCode.NovelNotFound, "không tìm thấy truyện"));
            
            if (!novel.IsApproved) return Result<ChapterDto>.Fail(new Error(ErrorCode.CanAddChapter, "Truyện chưa được Admin duyệt, bạn không thể thêm chương!"));
            
            var currentUserId = _currentUserContext.UserId;
            if (novel.UploaderId != currentUserId) return Result<ChapterDto>.Fail(new Error(ErrorCode.CanAddChapter, "Bạn không có quyền thêm chương vào truyện này"));
            
            var chapterNumberExists = await _chapterRepo.IsChapterNumberExistsAsync(request.NovelId, request.ChapterNumber);
            if (chapterNumberExists) return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterNumberExists, "Truyện đã tồn tại chapter này r"));

            if (request.price < 0) return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterNotBeNegative, "Giá chương truyện không được âm"));
                
            var wordCount = request.Content.Length;
            var newChapter = new Chapter
            {
                NovelId = request.NovelId,
                Title = request.Title,
                ChapterNumber = request.ChapterNumber,
                Price = request.price,
                WordCount = wordCount
            };
            
            var objectName = $"chapters/{request.NovelId}/{newChapter.Id}.txt";
            var storageUrl = await _storageService.UploadContentAsync(objectName, request.Content);
            newChapter.StorageUrl = storageUrl;
            
            await _chapterRepo.AddAsync(newChapter,ct);
            await _chapterRepo.SaveChangesAsync(ct);
            return Result<ChapterDto>.Ok(ChapterDto.MapToDto(newChapter));
        }
    }
}
