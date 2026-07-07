using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Queries.GetUserRoles
{
    public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, Result<List<RoleDto>>>
    {
        private readonly IRoleRepo _roleRepo;
        private readonly IUserRepo _userRepo;

        public GetUserRolesQueryHandler(IRoleRepo roleRepo, IUserRepo userRepo)
        {
            _roleRepo = roleRepo;
            _userRepo = userRepo;
        }

        public async Task<Result<List<RoleDto>>> Handle(GetUserRolesQuery request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result<List<RoleDto>>.Fail(new Error(ErrorCode.UserNotFound, "User không tồn tại."));

            var roleNames = await _userRepo.GetRolesAsync(request.UserId, ct);
            var allRoles = await _roleRepo.GetAllWithCountsAsync(ct);
            var userRoles = allRoles.Where(r => roleNames.Contains(r.Name)).ToList();
            var dtoList = userRoles.Select(RoleDto.MapToDto).ToList();
            return Result<List<RoleDto>>.Ok(dtoList);
        }
    }
}
