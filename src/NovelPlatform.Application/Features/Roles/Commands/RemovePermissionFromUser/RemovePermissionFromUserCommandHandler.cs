using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.RemovePermissionFromUser
{
    public class RemovePermissionFromUserCommandHandler : IRequestHandler<RemovePermissionFromUserCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;

        public RemovePermissionFromUserCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<bool>> Handle(RemovePermissionFromUserCommand request, CancellationToken ct)
        {
            var existing = await _roleRepo.GetUserPermissionAsync(request.UserId, request.PermissionKey, ct);
            if (existing == null)
                return Result<bool>.Fail(new Error(ErrorCode.PermissionNotFound, "User không có Permission này."));

            await _roleRepo.RemoveUserPermissionAsync(existing, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
