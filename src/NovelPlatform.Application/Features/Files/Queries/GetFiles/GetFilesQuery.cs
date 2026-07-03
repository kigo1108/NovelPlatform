using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Application.Features.Files.DTOs;

namespace NovelPlatform.Application.Features.Files.Queries.GetFiles
{
    public record GetFilesQuery(int PageNumber = 1, int PageSize = 10, FileCategory? Category = null) : IRequest<Result<ResultPaging<FileStorageDto>>>;
}
