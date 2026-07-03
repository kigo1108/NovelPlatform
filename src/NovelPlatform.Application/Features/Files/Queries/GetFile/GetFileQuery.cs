using System;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Application.Features.Files.DTOs;

namespace NovelPlatform.Application.Features.Files.Queries.GetFile
{
    public record GetFileQuery(Guid FileId) : IRequest<Result<FileStorageDto>>;
}
