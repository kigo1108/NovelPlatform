using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Roles.Queries.GetRoles
{
    public record GetRolesQuery() : IRequest<Result<List<RoleDto>>>;
}
