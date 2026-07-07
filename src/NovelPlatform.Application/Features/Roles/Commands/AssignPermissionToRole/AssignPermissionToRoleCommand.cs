using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.AssignPermissionToRole
{
    public record AssignPermissionToRoleCommand(
        Guid RoleId,
        string PermissionKey
    ) : IRequest<Result<bool>>;
}
