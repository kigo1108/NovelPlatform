using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

using System.Text.Json.Serialization;

namespace NovelPlatform.Application.Features.Novels.Commands.UpdateNovel
{
    public record UpdateNovelCommand(
        [property: JsonIgnore] Guid Id,
        string? Title,
        string? Description,
        Guid? CoverFileId,
        Guid? AuthorId,
        NovelStatus? Status,
        List<Guid>? GenreIds
    ) : IRequest<Result<NovelDto>>;
}
