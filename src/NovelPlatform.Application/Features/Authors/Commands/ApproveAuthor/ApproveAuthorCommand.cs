using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor
{
    public record ApproveAuthorCommand(
        Guid Id,
        AuthorStatus Status // Approved hoặc Rejected
    ) : IRequest<Result<AuthorDto>>;
}
