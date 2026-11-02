using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkUploadTxt
{
    public class BulkUploadTxtCommandHandler : IRequestHandler<BulkUploadTxtCommand, Result<int>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly INovelRepo _novelRepo;
        private readonly IStorageService _storageService;
        private readonly ICurrentUserContext _currentUserContext;

        public BulkUploadTxtCommandHandler(
            IChapterRepo chapterRepo,
            INovelRepo novelRepo,
            IStorageService storageService,
            ICurrentUserContext currentUserContext)
        {
            _chapterRepo = chapterRepo;
            _novelRepo = novelRepo;
            _storageService = storageService;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<int>> Handle(BulkUploadTxtCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetNovelWithDetailsAsync(request.NovelId, ct);
            if (novel == null)
            {
                return Result<int>.Fail(new Error(ErrorCode.NovelNotFound, "Không tìm thấy truyện"));
            }

            if (!novel.IsApproved)
            {
                return Result<int>.Fail(new Error(ErrorCode.CanAddChapter, "Truyện chưa được Admin duyệt, bạn không thể thêm chương!"));
            }

            var currentUserId = _currentUserContext.UserId;
            if (novel.UploaderId != currentUserId)
            {
                return Result<int>.Fail(new Error(ErrorCode.CanAddChapter, "Bạn không có quyền thêm chương vào truyện này"));
            }

            if (string.IsNullOrWhiteSpace(request.TextContent))
            {
                return Result<int>.Fail(new Error(ErrorCode.InvalidInput, "Nội dung file không được để trống"));
            }

            // Tách các chương dựa vào mẫu: bắt đầu dòng hoặc ký tự ngắt dòng có 'Chương/Hồi/Tiết/Chapter' theo sau là số
            string pattern = @"(?=(?:\r?\n|^)\s*(?:Chương|Hồi|Tiết|Chapter)\s+\d+)";
            string[] rawChapters = Regex.Split(request.TextContent, pattern, RegexOptions.IgnoreCase);

            var lastChapter = await _chapterRepo.GetMaxChapterNumber(request.NovelId, ct);
            int nextChapter = lastChapter + 1;
            int addedCount = 0;

            foreach (var rawChap in rawChapters)
            {
                string plaintext = rawChap.Trim();

                // 1. Bỏ qua các đoạn quá ngắn (< 50 ký tự), thường là mục lục hoặc khoảng trống
                if (string.IsNullOrWhiteSpace(plaintext) || plaintext.Length < 50)
                {
                    continue;
                }

                // 2. Chỉ nhận các đoạn bắt đầu bằng từ khóa chương (loại bỏ phần giới thiệu, tóm tắt ở đầu sách)
                if (!Regex.IsMatch(plaintext, @"^(?:Chương|Hồi|Tiết|Chapter)\s+\d+", RegexOptions.IgnoreCase))
                {
                    continue;
                }

                // Lấy dòng đầu tiên làm tên chương (VD: "Chương 1: Bắt đầu")
                var lines = plaintext.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string chapterTitle = lines.Length > 0 ? lines[0].Trim() : $"Chương {nextChapter}";
                if (chapterTitle.Length > 200)
                {
                    chapterTitle = chapterTitle.Substring(0, 200);
                }

                var newChapter = new Chapter
                {
                    Id = Guid.NewGuid(),
                    NovelId = request.NovelId,
                    ChapterNumber = nextChapter,
                    Title = chapterTitle,
                    Price = request.PricePerChapter,
                    Status = ChapterStatus.Draft,
                };

                var objectName = $"chapters/{request.NovelId}/{newChapter.Id}.txt";
                var storageUrl = await _storageService.UploadContentAsync(objectName, plaintext);
                newChapter.StorageUrl = storageUrl;

                await _chapterRepo.AddAsync(newChapter, ct);
                nextChapter++;
                addedCount++;
            }

            if (addedCount == 0)
            {
                return Result<int>.Fail(new Error(ErrorCode.InvalidInput, "Không tìm thấy chương hợp lệ nào trong file TXT. Hãy chắc chắn các chương có định dạng 'Chương [số]'."));
            }

            await _chapterRepo.SaveChangesAsync(ct);
            return Result<int>.Ok(addedCount);
        }
    }
}
