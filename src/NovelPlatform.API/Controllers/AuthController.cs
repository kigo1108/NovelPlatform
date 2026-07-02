using MediatR;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Auth.Commands.Login;
using NovelPlatform.Application.Features.Auth.Commands.Register;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")] // Route sẽ là: /api/v1/auth
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            // MediatR sẽ tự động tìm đến RegisterCommandHandler
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                // Nếu lỗi (như trùng email, username), trả về mã 400 kèm nội dung lỗi
                return BadRequest(result);
            }

            // Trả về mã 200 OK kèm GUID của user mới
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                // Trả về mã 401 Unauthorized nếu sai tài khoản/mật khẩu
                return Unauthorized(result);
            }

            // Trả về mã 200 OK kèm theo chuỗi Token JWT
            return Ok(result);
        }
    }
}
