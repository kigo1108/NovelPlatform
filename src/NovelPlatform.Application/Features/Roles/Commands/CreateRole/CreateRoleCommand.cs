using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Roles.Commands.CreateRole
{
    public record CreateRoleCommand(
        string Name,
        string? Description
    ) : IRequest<Result<RoleDto>>;
}
