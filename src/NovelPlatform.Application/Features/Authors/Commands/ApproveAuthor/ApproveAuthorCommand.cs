using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;

using System.Text.Json.Serialization;

namespace NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor
{
    public record ApproveAuthorCommand(
        [property: JsonIgnore] Guid Id,
        AuthorStatus Status // Approved hoặc Rejected
    ) : IRequest<Result<AuthorDto>>;
}
