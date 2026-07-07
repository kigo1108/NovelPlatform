using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.DeleteRole
{
    public record DeleteRoleCommand(Guid Id) : IRequest<Result<bool>>;
}
