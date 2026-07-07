using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.AssignPermissionToUser
{
    public class AssignPermissionToUserCommandHandler : IRequestHandler<AssignPermissionToUserCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;
        private readonly IUserRepo _userRepo;

        public AssignPermissionToUserCommandHandler(IRoleRepo roleRepo, IUserRepo userRepo)
        {
            _roleRepo = roleRepo;
            _userRepo = userRepo;
        }

        public async Task<Result<bool>> Handle(AssignPermissionToUserCommand request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result<bool>.Fail(new Error(ErrorCode.UserNotFound, "User không tồn tại."));

            var permissionExists = await _roleRepo.PermissionKeyExistsAsync(request.PermissionKey, ct);
            if (!permissionExists)
                return Result<bool>.Fail(new Error(ErrorCode.PermissionNotFound, "Permission không tồn tại."));

            var existing = await _roleRepo.GetUserPermissionAsync(request.UserId, request.PermissionKey, ct);
            if (existing != null)
                return Result<bool>.Fail(new Error(ErrorCode.UserAlreadyHasPermission, "User đã có Permission này."));

            var userPermission = new UserPermission
            {
                UserId = request.UserId,
                PermissionKey = request.PermissionKey
            };

            await _roleRepo.AddUserPermissionAsync(userPermission, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
