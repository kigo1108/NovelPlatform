using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.AssignRoleToUser
{
    public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, Result<bool>>
    {
        private readonly IRoleRepo _roleRepo;
        private readonly IUserRepo _userRepo;

        public AssignRoleToUserCommandHandler(IRoleRepo roleRepo, IUserRepo userRepo)
        {
            _roleRepo = roleRepo;
            _userRepo = userRepo;
        }

        public async Task<Result<bool>> Handle(AssignRoleToUserCommand request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId, ct);
            if (user == null)
                return Result<bool>.Fail(new Error(ErrorCode.UserNotFound, "User không tồn tại."));

            var role = await _roleRepo.GetByIdAsync(request.RoleId, ct);
            if (role == null)
                return Result<bool>.Fail(new Error(ErrorCode.RoleNotFound, "Role không tồn tại."));

            var existing = await _roleRepo.GetUserRoleAsync(request.UserId, request.RoleId, ct);
            if (existing != null)
                return Result<bool>.Fail(new Error(ErrorCode.UserAlreadyHasRole, "User đã có Role này."));

            var userRole = new UserRole
            {
                UserId = request.UserId,
                RoleId = request.RoleId
            };

            await _roleRepo.AddUserRoleAsync(userRole, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<bool>.Ok(true);
        }
    }
}
