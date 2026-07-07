using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Queries.GetRolePermissions
{
    public class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, Result<List<string>>>
    {
        private readonly IRoleRepo _roleRepo;

        public GetRolePermissionsQueryHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<List<string>>> Handle(GetRolePermissionsQuery request, CancellationToken ct)
        {
            var role = await _roleRepo.GetByIdWithPermissionsAsync(request.RoleId, ct);
            if (role == null)
                return Result<List<string>>.Fail(new Error(ErrorCode.RoleNotFound, "Role không tồn tại."));

            var permissions = role.RolePermissions.Select(rp => rp.PermissionKey).ToList();
            return Result<List<string>>.Ok(permissions);
        }
    }
}
