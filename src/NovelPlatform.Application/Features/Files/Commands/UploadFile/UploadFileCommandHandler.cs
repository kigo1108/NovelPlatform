using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Application.Features.Files.DTOs;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Files.Commands.UploadFile
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Result<FileStorageDto>>
    {
        private readonly IFileStorageRepo _fileRepo;

        public UploadFileCommandHandler(IFileStorageRepo fileRepo)
        {
            _fileRepo = fileRepo;
        }

        public async Task<Result<FileStorageDto>> Handle(UploadFileCommand request, CancellationToken ct)
        {
            var extension = Path.GetExtension(request.FileName);
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", request.Category.ToString());

            // 1. Tạo thư mục nếu chưa tồn tại
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, storedFileName);

            // 2. Copy FileStream vào thư mục vật lý
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await request.FileStream.CopyToAsync(fileStream, ct);
            }

            // 3. Tạo entity FileStorage và lưu vào DB
            var fileStorage = new NovelPlatform.Domain.Entities.FileStorage
            {
                OriginalFileName = request.FileName,
                StoredFileName = storedFileName,
                Extension = extension.TrimStart('.'),
                FileSize = request.Length,
                FilePath = $"/uploads/{request.Category}/{storedFileName}",
                Category = request.Category,
                UploadedById = request.UploadedById
            };

            await _fileRepo.AddAsync(fileStorage, ct);
            await _fileRepo.SaveChangesAsync(ct);

            // 4. Sử dụng MapToDto để trả về FileStorageDto
            return Result<FileStorageDto>.Ok(FileStorageDto.MapToDto(fileStorage));
        }
    }
}
