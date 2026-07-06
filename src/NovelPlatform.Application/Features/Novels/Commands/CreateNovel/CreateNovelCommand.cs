using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Novels.Commands.CreateNovel
{
    public record CreateNovelCommand(
        string Title,
        string? Description,
        Guid? AuthorID,
        NovelType NovelType,
        Guid? CoverFileId
    ) : IRequest<Result<NovelDto>>;
}
