using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.RemoveRoleFromUser
{
    public class RemoveRoleFromUserCommandHandler : IRequestHandler<RemoveRoleFromUserCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;

        public RemoveRoleFromUserCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<bool>> Handle(RemoveRoleFromUserCommand request, CancellationToken ct)
        {
            var existing = await _roleRepo.GetUserRoleAsync(request.UserId, request.RoleId, ct);
            if (existing == null)
                return Result<bool>.Fail(new Error(ErrorCode.RoleNotFound, "User không có Role này."));

            await _roleRepo.RemoveUserRoleAsync(existing, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
