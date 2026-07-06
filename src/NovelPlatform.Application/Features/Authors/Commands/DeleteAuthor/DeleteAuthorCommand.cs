using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Authors.Commands.DeleteAuthor
{
    public record DeleteAuthorCommand(Guid Id) : IRequest<Result<bool>>;
}
