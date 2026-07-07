using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Queries.GetPermissions
{
    public class GetPermissionsQueryHandler : IRequestHandler<GetPermissionsQuery, Result<List<PermissionDto>>>
    {
        private readonly IRoleRepo _roleRepo;

        public GetPermissionsQueryHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<List<PermissionDto>>> Handle(GetPermissionsQuery request, CancellationToken ct)
        {
            var permissions = await _roleRepo.GetAllPermissionsAsync(ct);
            var dtoList = permissions.Select(PermissionDto.MapToDto).ToList();
            return Result<List<PermissionDto>>.Ok(dtoList);
        }
    }
}
