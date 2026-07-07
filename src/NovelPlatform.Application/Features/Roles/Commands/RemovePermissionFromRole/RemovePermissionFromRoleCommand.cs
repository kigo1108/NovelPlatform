using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.RemovePermissionFromRole
{
    public record RemovePermissionFromRoleCommand(
        Guid RoleId,
        string PermissionKey
    ) : IRequest<Result<bool>>;
}
