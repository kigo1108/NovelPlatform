using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Roles.Queries.GetRolePermissions
{
    public record GetRolePermissionsQuery(Guid RoleId) : IRequest<Result<List<string>>>;
}
