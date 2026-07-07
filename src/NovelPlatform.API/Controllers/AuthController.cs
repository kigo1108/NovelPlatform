using MediatR;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Auth.Commands.Login;
using NovelPlatform.Application.Features.Auth.Commands.Register;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;

namespace NovelPlatform.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")] // Route sẽ là: /api/v1/auth
    [Tags("1. Xác thực & Phân quyền (Auth)")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        [SwaggerOperation(Summary = "Đăng ký tài khoản", Description = "Đăng ký tài khoản mới. Yêu cầu nhập email và mật khẩu.")]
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
        [SwaggerOperation(Summary = "Đăng nhập hệ thống", Description = "Xác thực người dùng và trả về JWT Token.")]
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
