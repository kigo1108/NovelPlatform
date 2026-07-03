using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using NovelPlatform.Application.Features.Files.DTOs;

namespace NovelPlatform.Application.Features.Files.Queries.DownloadFile
{
    public class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, Result<FileDownloadResult>>
    {
        private static readonly Dictionary<string, string> _mimeMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["pdf"] = "application/pdf",
            ["jpg"] = "image/jpeg", ["jpeg"] = "image/jpeg", ["png"] = "image/png",
            ["gif"] = "image/gif", ["webp"] = "image/webp", ["bmp"] = "image/bmp",
            ["svg"] = "image/svg+xml", ["ico"] = "image/x-icon",
            ["mp4"] = "video/mp4", ["mp3"] = "audio/mpeg",
            ["doc"] = "application/msword",
            ["docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ["xls"] = "application/vnd.ms-excel",
            ["xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ["zip"] = "application/zip", ["txt"] = "text/plain", ["json"] = "application/json",
        };

        private readonly IFileStorageRepo _fileRepo;

        public DownloadFileQueryHandler(IFileStorageRepo fileRepo)
        {
            _fileRepo = fileRepo;
        }

        public async Task<Result<FileDownloadResult>> Handle(DownloadFileQuery request, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(request.FileId, ct);
            if (file == null)
                return Result<FileDownloadResult>.Fail(new Error(ErrorCode.NotFound, "File không tồn tại"));

            if (string.IsNullOrEmpty(file.FilePath))
                return Result<FileDownloadResult>.Fail(new Error(ErrorCode.NotFound, "Đường dẫn file không hợp lệ"));

            var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file.FilePath.TrimStart('/'));
            if (!File.Exists(physicalPath))
                return Result<FileDownloadResult>.Fail(new Error(ErrorCode.NotFound, "File vật lý không tồn tại trên hệ thống"));

            var data = await File.ReadAllBytesAsync(physicalPath, ct);

            var mimeType = _mimeMap.TryGetValue(file.Extension, out var type) ? type : "application/octet-stream";

            return Result<FileDownloadResult>.Ok(new FileDownloadResult(data, mimeType, file.OriginalFileName));
        }
    }
}
