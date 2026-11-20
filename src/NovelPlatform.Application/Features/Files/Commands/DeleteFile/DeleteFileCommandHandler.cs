using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Files.Commands.DeleteFile
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, Result<Unit>>
    {
        private readonly IFileStorageRepo _fileRepo;
        private readonly IStorageService _storageService;

        public DeleteFileCommandHandler(IFileStorageRepo fileRepo, IStorageService storageService)
        {
            _fileRepo = fileRepo;
            _storageService = storageService;
        }

        public async Task<Result<Unit>> Handle(DeleteFileCommand request, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(request.FileId, ct);
            if (file == null)
                return Result<Unit>.Fail(new Error(ErrorCode.NotFound, "File không tồn tại"));

            if (request.UserId.HasValue && file.UploadedById != request.UserId.Value)
                return Result<Unit>.Fail(new Error(ErrorCode.UnAuthorized, "Bạn không có quyền xóa file này"));

            if (!string.IsNullOrEmpty(file.FilePath))
            {
                var objectName = file.FilePath.TrimStart('/');
                try
                {
                    await _storageService.DeleteFileAsync(objectName, ct);
                }
                catch
                {

                }
                var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", objectName);
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }

            file.IsDeleted = true;
            await _fileRepo.SaveChangesAsync(ct);

            return Result<Unit>.Ok(Unit.Value);
        }
    }
}
