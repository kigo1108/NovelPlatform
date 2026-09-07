using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Auth.Commands.Login;
using NovelPlatform.Application.Features.Auth.Commands.Register;
using NovelPlatform.Domain.Common;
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
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Đăng nhập", Description = "Đăng nhập bằng Username và Password")]
        public async Task<ActionResult<Result<NovelPlatform.Application.DTOs.Auth.AuthResponse>>> Login(LoginCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Làm mới Token", Description = "Gia hạn phiên đăng nhập bằng Access Token cũ và Refresh Token")]
        public async Task<ActionResult<Result<NovelPlatform.Application.DTOs.Auth.AuthResponse>>> RefreshToken(NovelPlatform.Application.Features.Auth.Commands.RefreshToken.RefreshTokenCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }
    }
}
