using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Files.Commands.DeleteFile
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, Result<Unit>>
    {
        private readonly IFileStorageRepo _fileRepo;

        public DeleteFileCommandHandler(IFileStorageRepo fileRepo)
        {
            _fileRepo = fileRepo;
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
                var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file.FilePath.TrimStart('/'));
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }

            _fileRepo.Delete(file);
            await _fileRepo.SaveChangesAsync(ct);

            return Result<Unit>.Ok(Unit.Value);
        }
    }
}
