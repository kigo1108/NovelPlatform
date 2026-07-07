using System;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Users.Commands.UpdateUserProfile;
using NovelPlatform.Application.Features.Users.Queries.GetUserProfile;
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
                return Ok(result);
            }

            return BadRequest(result);
        }

        [HttpPut("me/profile")]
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
    }
}
