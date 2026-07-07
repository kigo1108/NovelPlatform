using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;
using System.Text.Json.Serialization;

namespace NovelPlatform.Application.Features.Authors.Commands.UpdateAuthor
{
    public record UpdateAuthorCommand(
        [property: JsonIgnore] Guid Id,
        string? Name,
        string? Description,
        Guid? AvatarFileId
    ) : IRequest<Result<AuthorDto>>;
}
