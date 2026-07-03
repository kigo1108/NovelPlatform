using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Repositories;
using NovelPlatform.Application.Features.Files.DTOs;

namespace NovelPlatform.Application.Features.Files.Queries.GetFiles
{
    public class GetFilesQueryHandler : IRequestHandler<GetFilesQuery, Result<ResultPaging<FileStorageDto>>>
    {
        private readonly IFileStorageRepo _fileRepo;

        public GetFilesQueryHandler(IFileStorageRepo fileRepo)
        {
            _fileRepo = fileRepo;
        }

        public async Task<Result<ResultPaging<FileStorageDto>>> Handle(GetFilesQuery request, CancellationToken ct)
        {
            var (items, totalCount) = await _fileRepo.GetFilesPagingAsync(request.PageNumber, request.PageSize, request.Category, ct);

            var dtoList = items.Select(f => FileStorageDto.MapToDto(f)).ToList();

            var pagingResult = new ResultPaging<FileStorageDto>().SetResponsePaging(dtoList, totalCount, request.PageSize);

            return Result<ResultPaging<FileStorageDto>>.Ok(pagingResult);
        }
    }
}
