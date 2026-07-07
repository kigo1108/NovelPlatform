using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Roles.Commands.UpdateRole
{
    public record UpdateRoleCommand(
        Guid Id,
        string Name,
        string? Description
    ) : IRequest<Result<RoleDto>>;
}
