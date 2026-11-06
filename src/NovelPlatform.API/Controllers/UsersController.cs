using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Roles.Commands.AssignPermissionToUser;
using NovelPlatform.Application.Features.Roles.Commands.AssignRoleToUser;
using NovelPlatform.Application.Features.Roles.Commands.RemovePermissionFromUser;
using NovelPlatform.Application.Features.Roles.Commands.RemoveRoleFromUser;
using NovelPlatform.Application.Features.Roles.Queries.GetUserPermissions;
using NovelPlatform.Application.Features.Roles.Queries.GetUserRoles;
using NovelPlatform.Application.Features.Users.Commands.UpdateUserProfile;
using NovelPlatform.Application.Features.Users.Queries.GetUserProfile;
using NovelPlatform.Application.Features.Users.Queries.GetUsers;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    [Tags("2. Quản lý Người dùng (Users)")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("me/profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var currentUserIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(currentUserIdString, out var currentUserId))
            {
                return Unauthorized("Không tìm thấy thông tin xác thực.");
            }

            var query = new GetUserProfileQuery(currentUserId);
            var result = await _mediator.Send(query);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("{id}/profile")]
        [SwaggerOperation(Summary = "Xem hồ sơ người dùng", Description = "Lấy thông tin công khai của người dùng theo ID.")]
        public async Task<IActionResult> GetProfile(Guid id)
        {
            var query = new GetUserProfileQuery(id);
            var result = await _mediator.Send(query);

            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }

            return BadRequest(result);
        }

        [HttpPut("me/update/profile")]
        [SwaggerOperation(Summary = "Cập nhật hồ sơ cá nhân", Description = "Cập nhật thông tin của người dùng đang đăng nhập.")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        // ===== Admin: Quản lý Role & Permission của User =====

        [HttpGet("{id}/roles")]
        [Authorize(Policy = "CanManageUser")]
        [SwaggerOperation(Summary = "[Admin] Xem Role của User", Description = "Yêu cầu quyền 'user.manage'. Lấy danh sách Role đã gán cho User.")]
        public async Task<IActionResult> GetUserRoles(Guid id)
        {
            var result = await _mediator.Send(new GetUserRolesQuery(id));
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPost("{id}/roles")]
        [Authorize(Policy = "CanManageUser")]
        [SwaggerOperation(Summary = "[Admin] Gán Role cho User", Description = "Yêu cầu quyền 'user.manage'. Thêm Role vào User.")]
        public async Task<IActionResult> AssignRole(Guid id, [FromBody] AssignRoleToUserCommand command)
        {
            command = command with { UserId = id };
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}/roles/{roleId}")]
        [Authorize(Policy = "CanManageUser")]
        [SwaggerOperation(Summary = "[Admin] Gỡ Role khỏi User", Description = "Yêu cầu quyền 'user.manage'. Xoá Role ra khỏi User.")]
        public async Task<IActionResult> RemoveRole(Guid id, Guid roleId)
        {
            var result = await _mediator.Send(new RemoveRoleFromUserCommand(id, roleId));
            if (result.IsSuccess) return NoContent();
            return BadRequest(result.Error);
        }

        [HttpGet("{id}/permissions")]
        [Authorize(Policy = "CanManageUser")]
        [SwaggerOperation(Summary = "[Admin] Xem Permission của User", Description = "Yêu cầu quyền 'user.manage'. Lấy tất cả Permission (gộp từ Role + gán trực tiếp).")]
        public async Task<IActionResult> GetUserPermissions(Guid id)
        {
            var result = await _mediator.Send(new GetUserPermissionsQuery(id));
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPost("{id}/permissions")]
        [Authorize(Policy = "CanManageUser")]
        [SwaggerOperation(Summary = "[Admin] Gán Permission cho User", Description = "Yêu cầu quyền 'user.manage'. Gán Permission trực tiếp cho User (không qua Role).")]
        public async Task<IActionResult> AssignPermission(Guid id, [FromBody] AssignPermissionToUserCommand command)
        {
            command = command with { UserId = id };
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}/permissions/{permissionKey}")]
        [Authorize(Policy = "CanManageUser")]
        [SwaggerOperation(Summary = "[Admin] Gỡ Permission khỏi User", Description = "Yêu cầu quyền 'user.manage'. Xoá Permission trực tiếp khỏi User.")]
        public async Task<IActionResult> RemovePermission(Guid id, string permissionKey)
        {
            var result = await _mediator.Send(new RemovePermissionFromUserCommand(id, permissionKey));
            if (result.IsSuccess) return NoContent();
            return BadRequest(result.Error);
        }

        [HttpGet("Users")]
        [Authorize(Policy = "RequireRootRole")]
        [SwaggerOperation(Summary = "[Admin] Lấy danh sách User", Description = "Yêu cầu quyền 'user.manage'. Lấy danh sách User có phân trang")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
    }
}
