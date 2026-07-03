using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using NovelPlatform.Application.Features.Files.DTOs;

namespace NovelPlatform.Application.Features.Files.Queries.GetFile
{
    public class GetFileQueryHandler : IRequestHandler<GetFileQuery, Result<FileStorageDto>>
    {
        private readonly IFileStorageRepo _fileRepo;

        public GetFileQueryHandler(IFileStorageRepo fileRepo)
        {
            _fileRepo = fileRepo;
        }

        public async Task<Result<FileStorageDto>> Handle(GetFileQuery request, CancellationToken ct)
        {
            var file = await _fileRepo.GetByIdAsync(request.FileId, ct);
            if (file == null)
                return Result<FileStorageDto>.Fail(new Error(ErrorCode.NotFound, "File không tồn tại"));

            return Result<FileStorageDto>.Ok(FileStorageDto.MapToDto(file));
        }
    }
}
