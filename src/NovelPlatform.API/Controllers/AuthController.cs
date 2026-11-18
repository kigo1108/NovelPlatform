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

        [HttpPost("verify-email")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Xác thực email", Description = "Kích hoạt tài khoản bằng mã xác thực gửi qua Gmail")]
        public async Task<ActionResult<Result<bool>>> VerifyEmail([FromBody] NovelPlatform.Application.Features.Auth.Commands.VerifyEmail.VerifyEmailCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("resend-verification")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Gửi lại email xác thực", Description = "Gửi lại mã xác thực kích hoạt tài khoản về Gmail")]
        public async Task<ActionResult<Result<bool>>> ResendVerification([FromBody] NovelPlatform.Application.Features.Auth.Commands.ResendVerificationEmail.ResendVerificationEmailCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Yêu cầu quên mật khẩu", Description = "Gửi mã đặt lại mật khẩu về hòm thư Gmail")]
        public async Task<ActionResult<Result<bool>>> ForgotPassword([FromBody] NovelPlatform.Application.Features.Auth.Commands.ForgotPassword.ForgotPasswordCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Đặt lại mật khẩu mới", Description = "Đặt lại mật khẩu mới bằng mã xác thực đã nhận qua Gmail")]
        public async Task<ActionResult<Result<bool>>> ResetPassword([FromBody] NovelPlatform.Application.Features.Auth.Commands.ResetPassword.ResetPasswordCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return BadRequest(result);
            return Ok(result);
        }
    }
}
