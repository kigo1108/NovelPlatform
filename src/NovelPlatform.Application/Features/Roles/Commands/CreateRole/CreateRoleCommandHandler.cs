using MediatR;
using NovelPlatform.Application.DTOs.Roles;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Roles.Commands.CreateRole
{
    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<RoleDto>>
    {
        private readonly IRoleRepo _roleRepo;

        public CreateRoleCommandHandler(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<Result<RoleDto>> Handle(CreateRoleCommand request, CancellationToken ct)
        {
            var exists = await _roleRepo.IsNameExistsAsync(request.Name, ct);
            if (exists)
                return Result<RoleDto>.Fail(new Error(ErrorCode.RoleNameExists, "Tên Role đã tồn tại."));

            var role = new Role
            {
                Name = request.Name,
                Description = request.Description
            };

            await _roleRepo.AddAsync(role, ct);
            await _roleRepo.SaveChangesAsync(ct);
            return Result<RoleDto>.Ok(RoleDto.MapToDto(role));
        }
    }
}
