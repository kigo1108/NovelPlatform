using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Roles.Commands.AssignPermissionToRole;
using NovelPlatform.Application.Features.Roles.Commands.CreateRole;
using NovelPlatform.Application.Features.Roles.Commands.DeleteRole;
using NovelPlatform.Application.Features.Roles.Commands.RemovePermissionFromRole;
using NovelPlatform.Application.Features.Roles.Commands.UpdateRole;
using NovelPlatform.Application.Features.Roles.Queries.GetPermissions;
using NovelPlatform.Application.Features.Roles.Queries.GetRolePermissions;
using NovelPlatform.Application.Features.Roles.Queries.GetRoles;
using Swashbuckle.AspNetCore.Annotations;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize(Policy = "CanManageUser")]
    [Tags("6. Quản lý Phân quyền (Roles & Permissions)")]
    public class RolesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách Role", Description = "Yêu cầu quyền 'user.manage'. Lấy tất cả Role kèm số lượng User và Permission.")]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _mediator.Send(new GetRolesQuery());
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Tạo Role mới", Description = "Yêu cầu quyền 'user.manage'. Tạo một nhóm quyền mới.")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return CreatedAtAction(nameof(GetRoles), result.Data);
            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Cập nhật Role", Description = "Yêu cầu quyền 'user.manage'. Sửa tên hoặc mô tả của Role.")]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleCommand command)
        {
            command = command with { Id = id };
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Xoá Role", Description = "Yêu cầu quyền 'user.manage'. Xoá mềm Role.")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            var result = await _mediator.Send(new DeleteRoleCommand(id));
            if (result.IsSuccess) return NoContent();
            return BadRequest(result.Error);
        }

        [HttpGet("permissions")]
        [SwaggerOperation(Summary = "Lấy danh sách Permission", Description = "Yêu cầu quyền 'user.manage'. Lấy tất cả Permission hệ thống (nhóm theo ResourceGroup).")]
        public async Task<IActionResult> GetPermissions()
        {
            var result = await _mediator.Send(new GetPermissionsQuery());
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpGet("{id}/permissions")]
        [SwaggerOperation(Summary = "Xem Permission của Role", Description = "Yêu cầu quyền 'user.manage'. Lấy danh sách Permission đã gán cho Role.")]
        public async Task<IActionResult> GetRolePermissions(Guid id)
        {
            var result = await _mediator.Send(new GetRolePermissionsQuery(id));
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPost("{id}/permissions")]
        [SwaggerOperation(Summary = "Gán Permission cho Role", Description = "Yêu cầu quyền 'user.manage'. Thêm Permission vào Role.")]
        public async Task<IActionResult> AssignPermission(Guid id, [FromBody] AssignPermissionToRoleCommand command)
        {
            command = command with { RoleId = id };
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}/permissions/{permissionKey}")]
        [SwaggerOperation(Summary = "Gỡ Permission khỏi Role", Description = "Yêu cầu quyền 'user.manage'. Xoá Permission ra khỏi Role.")]
        public async Task<IActionResult> RemovePermission(Guid id, string permissionKey)
        {
            var result = await _mediator.Send(new RemovePermissionFromRoleCommand(id, permissionKey));
            if (result.IsSuccess) return NoContent();
            return BadRequest(result.Error);
        }
    }
}
