using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Authors.Commands.CreateAuthor
{
    public record CreateAuthorCommand(
        string Name,
        string? Description,
        Guid? AvatarFileId
    ) : IRequest<Result<AuthorDto>>;
}
