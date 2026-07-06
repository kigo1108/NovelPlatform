using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Novels.Commands.UpdateNovel
{
    public record UpdateNovelCommand(
        Guid Id,
        string? Title,
        string? Description,
        Guid? CoverFileId,
        Guid? AuthorId,
        NovelStatus Status
    ) : IRequest<Result<NovelDto>>;
}
