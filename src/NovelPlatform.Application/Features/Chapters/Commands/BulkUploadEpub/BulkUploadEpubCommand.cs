using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkUploadEpub
{
    public record BulkUploadEpubCommand(
        Guid NovelId,
        byte[] EpubContent,
        decimal PricePerChapter
    ) : IRequest<Result<int>>; // Trả về số lượng chương được thêm thành công
}
