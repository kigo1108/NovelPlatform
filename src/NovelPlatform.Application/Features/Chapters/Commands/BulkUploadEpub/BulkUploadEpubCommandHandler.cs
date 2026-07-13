using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using VersOne.Epub;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkUploadEpub
{
    public class BulkUploadEpubCommandHandler : IRequestHandler<BulkUploadEpubCommand, Result<int>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly INovelRepo _novelRepo;
        private readonly IStorageService _storageService;
        private readonly ICurrentUserContext _currentUserContext;

        public BulkUploadEpubCommandHandler(IChapterRepo chapterRepo,
            INovelRepo novelRepo,
            IStorageService storageService,
            ICurrentUserContext currentUserContext)
        {
            _chapterRepo = chapterRepo;
            _novelRepo = novelRepo;
            _storageService = storageService;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<int>> Handle(BulkUploadEpubCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetNovelWithDetailsAsync(request.NovelId, ct);
            if (novel == null) return Result<int>.Fail(new Error(ErrorCode.NovelNotFound, "Không tìm thấy truyện"));
            
            if (!novel.IsApproved) return Result<int>.Fail(new Error(ErrorCode.CanAddChapter, "Truyện chưa được Admin duyệt, bạn không thể thêm chương!"));
            
            var currentUserId = _currentUserContext.UserId;
            if (novel.UploaderId != currentUserId) return Result<int>.Fail(new Error(ErrorCode.CanAddChapter, "Bạn không có quyền thêm chương vào truyện này"));
            EpubBook book = null;
            using (var stream = new MemoryStream(request.EpubContent))
            {
                 book = await EpubReader.ReadBookAsync(stream);
            }
            int addedCount = 0;
            var lastChapter = await _chapterRepo.GetMaxChapterNumber(request.NovelId,ct);
            int nextChapter = lastChapter + 1;
            // 1. Gom tất cả các file HTML trong EPUB lại thành một cục duy nhất
            var allHtmlContent = string.Join("\n", book.ReadingOrder.Select(c => c.Content));

            // 2. Lọc bỏ toàn bộ thẻ HTML để lấy Text thuần
            string fullPlainText = System.Text.RegularExpressions.Regex.Replace(allHtmlContent, "<.*?>", string.Empty);

            // 3. Thuật toán cắt chương (Cắt ngay TRƯỚC chữ "Chương" và một con số)
            string pattern = @"(?=\bChương\s+\d+\b)";
            string[] rawChapters = System.Text.RegularExpressions.Regex.Split(fullPlainText, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            foreach (var rawChap in rawChapters)
            {
                string plaintext = rawChap.Trim();
                
                // 1. Bỏ qua các chương quá ngắn (< 200 ký tự). 
                // Điều này giúp loại bỏ tự động các dòng Mục Lục (vì mỗi dòng mục lục sau khi bị cắt chỉ dài tầm 20-50 ký tự).
                if (string.IsNullOrEmpty(plaintext) || plaintext.Length <= 200)
                {
                    continue;
                }

                // 2. Phải bắt đầu bằng chữ "Chương" (Loại bỏ cục Text giới thiệu ở đầu sách không phải là chương)
                if (!plaintext.StartsWith("Chương", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Lấy dòng đầu tiên làm tên chương (VD: "Chương 1: Bắt đầu")
                var lines = plaintext.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string chapterTitle = lines.Length > 0 ? lines[0].Trim() : $"Chương {nextChapter}";
                if (chapterTitle.Length > 200) chapterTitle = chapterTitle.Substring(0, 200);

                var newChapter = new Chapter
                {
                    Id = Guid.NewGuid(),
                    NovelId = request.NovelId,
                    ChapterNumber = nextChapter,
                    Title = chapterTitle,
                    Price = request.PricePerChapter,
                    Status = ChapterStatus.Published,
                };
                
                var objectName = $"chapters/{request.NovelId}/{newChapter.Id}.txt";
                var storageUrl = await _storageService.UploadContentAsync(objectName, plaintext);
                newChapter.StorageUrl = storageUrl;
                
                await _chapterRepo.AddAsync(newChapter, ct);
                nextChapter++;
                addedCount++;
            }
            await _chapterRepo.SaveChangesAsync(ct);
            return Result<int>.Ok(addedCount);
        }
    }
}
