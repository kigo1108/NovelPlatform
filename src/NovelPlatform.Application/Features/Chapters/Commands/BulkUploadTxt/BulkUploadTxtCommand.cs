using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkUploadTxt
{
    public record BulkUploadTxtCommand(
        Guid NovelId,
        string TextContent,
        decimal PricePerChapter
    ) : IRequest<Result<int>>;
}
