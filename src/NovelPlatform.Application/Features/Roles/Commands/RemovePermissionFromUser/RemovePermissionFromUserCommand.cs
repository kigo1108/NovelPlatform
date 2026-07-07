using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.RemovePermissionFromUser
{
    public record RemovePermissionFromUserCommand(
        Guid UserId,
        string PermissionKey
    ) : IRequest<Result<bool>>;
}
