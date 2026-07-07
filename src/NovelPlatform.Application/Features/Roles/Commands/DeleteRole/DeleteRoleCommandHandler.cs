using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.DeleteRole
{
    public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;

        public DeleteRoleCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<bool>> Handle(DeleteRoleCommand request, CancellationToken ct)
        {
            var role = await _roleRepo.GetByIdAsync(request.Id, ct);
            if (role == null)
                return Result<bool>.Fail(new Error(ErrorCode.RoleNotFound, "Role không tồn tại."));

            role.IsDeleted = true;
            _roleRepo.Update(role, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
