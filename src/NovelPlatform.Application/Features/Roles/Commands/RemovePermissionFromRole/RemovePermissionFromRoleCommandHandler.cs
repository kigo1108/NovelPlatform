using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.RemovePermissionFromRole
{
    public class RemovePermissionFromRoleCommandHandler : IRequestHandler<RemovePermissionFromRoleCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;

        public RemovePermissionFromRoleCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<bool>> Handle(RemovePermissionFromRoleCommand request, CancellationToken ct)
        {
            var existing = await _roleRepo.GetRolePermissionAsync(request.RoleId, request.PermissionKey, ct);
            if (existing == null)
                return Result<bool>.Fail(new Error(ErrorCode.PermissionNotFound, "Role không có Permission này."));

            await _roleRepo.RemoveRolePermissionAsync(existing, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
