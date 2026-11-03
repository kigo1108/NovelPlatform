using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkPublishChapters
{
    public record BulkPublishChaptersCommand(
        Guid NovelId,
        List<BulkPublishChapterItem> Items
    ) : IRequest<Result>;
}
