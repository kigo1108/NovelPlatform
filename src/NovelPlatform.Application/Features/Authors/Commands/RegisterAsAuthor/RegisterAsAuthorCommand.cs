using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Authors.Commands.RegisterAsAuthor
{
    public record RegisterAsAuthorCommand(
        string? Description,
        string? Name = null
    ) : IRequest<Result<AuthorDto>>;
}
