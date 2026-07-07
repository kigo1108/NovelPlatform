using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Queries.GetRoles
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, Result<List<RoleDto>>>
    {
        private readonly IRoleRepo _roleRepo;

        public GetRolesQueryHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<List<RoleDto>>> Handle(GetRolesQuery request, CancellationToken ct)
        {
            var roles = await _roleRepo.GetAllWithCountsAsync(ct);
            var dtoList = roles.Select(RoleDto.MapToDto).ToList();
            return Result<List<RoleDto>>.Ok(dtoList);
        }
    }
}
