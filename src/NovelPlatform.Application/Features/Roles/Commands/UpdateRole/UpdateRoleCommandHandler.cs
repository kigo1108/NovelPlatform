using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result<RoleDto>>
    {
        private readonly IRoleRepo _roleRepo;

        public UpdateRoleCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<RoleDto>> Handle(UpdateRoleCommand request, CancellationToken ct)
        {
            var role = await _roleRepo.GetByIdAsync(request.Id, ct);
            if (role == null)
                return Result<RoleDto>.Fail(new Error(ErrorCode.RoleNotFound, "Role không tồn tại."));

            var nameExists = await _roleRepo.IsNameExistsAsync(request.Name, request.Id, ct);
            if (nameExists)
                return Result<RoleDto>.Fail(new Error(ErrorCode.RoleNameExists, "Tên Role đã tồn tại."));

            role.Name = request.Name;
            role.Description = request.Description;

            _roleRepo.Update(role, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<RoleDto>.Ok(RoleDto.MapToDto(role));
        }
    }
}
