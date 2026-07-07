using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.RemoveRoleFromUser
{
    public record RemoveRoleFromUserCommand(
        Guid UserId,
        Guid RoleId
    ) : IRequest<Result<bool>>;
}
