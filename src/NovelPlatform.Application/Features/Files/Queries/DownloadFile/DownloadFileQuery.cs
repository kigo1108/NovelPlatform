using System;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Application.Features.Files.DTOs;

namespace NovelPlatform.Application.Features.Files.Queries.DownloadFile
{
    public record DownloadFileQuery(Guid FileId) : IRequest<Result<FileDownloadResult>>;
}
