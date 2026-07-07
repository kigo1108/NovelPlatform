using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.AssignRoleToUser
{
    public record AssignRoleToUserCommand(
        Guid UserId,
        Guid RoleId
    ) : IRequest<Result<bool>>;
}
