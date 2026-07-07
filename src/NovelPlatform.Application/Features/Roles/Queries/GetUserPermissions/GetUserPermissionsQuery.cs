using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Roles.Queries.GetUserPermissions
{
    public record GetUserPermissionsQuery(Guid UserId) : IRequest<Result<List<string>>>;
}
