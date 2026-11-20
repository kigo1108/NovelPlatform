using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Application.Features.Files.DTOs;
using NovelPlatform.Domain.Repositories;
using NovelPlatform.Application.Interfaces;

namespace NovelPlatform.Application.Features.Files.Commands.UploadFile
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Result<FileStorageDto>>
    {
        private readonly IFileStorageRepo _fileRepo;
        private readonly IStorageService _storageService;


        public UploadFileCommandHandler(IFileStorageRepo fileRepo, IStorageService storageService)
        {
            _fileRepo = fileRepo;
            _storageService = storageService;
        }

        public async Task<Result<FileStorageDto>> Handle(UploadFileCommand request, CancellationToken ct)
        {
            var extension = Path.GetExtension(request.FileName);
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var objectName = $"uploads/{request.Category}/{storedFileName}";
            await _storageService.UploadFileAsync(objectName, request.FileStream, request.ContentType, ct);

            var fileStorage = new NovelPlatform.Domain.Entities.FileStorage
            {
                OriginalFileName = request.FileName,
                StoredFileName = storedFileName,
                Extension = extension.TrimStart('.'),
                FileSize = request.Length,
                FilePath = objectName,
                Category = request.Category,
                UploadedById = request.UploadedById
            };
            await _fileRepo.AddAsync(fileStorage, ct);
            await _fileRepo.SaveChangesAsync(ct);
            return Result<FileStorageDto>.Ok(FileStorageDto.MapToDto(fileStorage));
        }
    }
}
