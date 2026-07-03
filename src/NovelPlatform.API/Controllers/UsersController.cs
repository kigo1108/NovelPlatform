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

        [HttpPut("{id:guid}/profile")]
        public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateUserProfileCommand command)
        {
            // Kiểm tra Auth: User chỉ được sửa Profile của chính mình
            var currentUserIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(currentUserIdString, out var currentUserId) || currentUserId != id)
            {
                return Forbid("Bạn không có quyền chỉnh sửa hồ sơ của người khác.");
            }

            if (id != command.UserId)
            {
                return BadRequest("ID trên đường dẫn không khớp với ID trong payload.");
            }

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
