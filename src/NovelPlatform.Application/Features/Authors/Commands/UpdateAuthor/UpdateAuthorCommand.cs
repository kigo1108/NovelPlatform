using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Authors.Commands.UpdateAuthor
{
    public record UpdateAuthorCommand(
        Guid Id,
        string? Name,
        string? Description,
        Guid? AvatarFileId
    ) : IRequest<Result<AuthorDto>>;
}
