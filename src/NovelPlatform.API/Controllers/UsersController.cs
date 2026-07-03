using System;
using System.Threading.Tasks;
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

        [HttpGet("{id:guid}/profile")]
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
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileCommand command)
        {
            // Tự động lấy ID từ Token của người đang đăng nhập
            var currentUserIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(currentUserIdString, out var currentUserId))
            {
                return Unauthorized("Không tìm thấy thông tin xác thực.");
            }

            // Ghi đè ID vào Payload, bất chấp Frontend gửi ID gì lên
            var secureCommand = command with { UserId = currentUserId };

            var result = await _mediator.Send(secureCommand);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
