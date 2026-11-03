using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Chapters.Commands.BulkUnpublishChapters
{
    public record BulkUnpublishChaptersCommand(
        Guid NovelId,
        List<Guid> ChapterIds
    ) : IRequest<Result>;
}
