using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.AssignPermissionToRole
{
    public class AssignPermissionToRoleCommandHandler : IRequestHandler<AssignPermissionToRoleCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;

        public AssignPermissionToRoleCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<bool>> Handle(AssignPermissionToRoleCommand request, CancellationToken ct)
        {
            var role = await _roleRepo.GetByIdAsync(request.RoleId, ct);
            if (role == null)
                return Result<bool>.Fail(new Error(ErrorCode.RoleNotFound, "Role không tồn tại."));

            var permissionExists = await _roleRepo.PermissionKeyExistsAsync(request.PermissionKey, ct);
            if (!permissionExists)
                return Result<bool>.Fail(new Error(ErrorCode.PermissionNotFound, "Permission không tồn tại."));

            var existing = await _roleRepo.GetRolePermissionAsync(request.RoleId, request.PermissionKey, ct);
            if (existing != null)
                return Result<bool>.Fail(new Error(ErrorCode.RoleAlreadyHasPermission, "Role đã có Permission này."));

            var rolePermission = new RolePermission
            {
                RoleId = request.RoleId,
                PermissionKey = request.PermissionKey
            };

            await _roleRepo.AddRolePermissionAsync(rolePermission, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
