using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.AssignPermissionToUser
{
    public record AssignPermissionToUserCommand(
        Guid UserId,
        string PermissionKey
    ) : IRequest<Result<bool>>;
}
