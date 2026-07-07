using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Roles.Queries.GetUserRoles
{
    public record GetUserRolesQuery(Guid UserId) : IRequest<Result<List<RoleDto>>>;
}
