using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Roles.Queries.GetPermissions
{
    public record GetPermissionsQuery() : IRequest<Result<List<PermissionDto>>>;
}
