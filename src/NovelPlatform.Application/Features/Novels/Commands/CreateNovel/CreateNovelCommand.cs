using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;
using System.ComponentModel;

namespace NovelPlatform.Application.Features.Novels.Commands.CreateNovel
{
    public record CreateNovelCommand(
        string Title,
        string? Description,
        Guid? AuthorID,
        NovelType NovelType,
        Guid? CoverFileId,
        List<Guid> GenreIds
    ) : IRequest<Result<NovelDto>>;
}
