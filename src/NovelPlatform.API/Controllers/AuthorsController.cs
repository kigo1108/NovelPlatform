using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor;
using NovelPlatform.Application.Features.Authors.Commands.CreateAuthor;
using NovelPlatform.Application.Features.Authors.Commands.RegisterAsAuthor;
using NovelPlatform.Application.Features.Authors.Commands.DeleteAuthor;
using NovelPlatform.Application.Features.Authors.Commands.UpdateAuthor;
using NovelPlatform.Application.Features.Authors.Queries.GetAuthorById;
using NovelPlatform.Application.Features.Authors.Queries.GetAuthors;
using Swashbuckle.AspNetCore.Annotations;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Tags("4. Quản lý Tác giả (Authors)")]
    public class AuthorsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthorsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách tác giả", Description = "Lấy danh sách tác giả có phân trang và tìm kiếm")]
        public async Task<IActionResult> GetAuthors([FromQuery] GetAuthorsQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Lấy chi tiết tác giả", Description = "Lấy thông tin chi tiết của một tác giả theo ID")]
        public async Task<IActionResult> GetAuthor(Guid id)
        {
            var result = await _mediator.Send(new GetAuthorByIdQuery(id));
            if (result.IsSuccess) return Ok(result.Data);
            return NotFound(result.Error);
        }

        [HttpPost]
        [Authorize]
        [SwaggerOperation(Summary = "Tạo tác giả mới", Description = "Yêu cầu đăng nhập. Tạo hồ sơ tác giả mới, mặc định là Pending.")]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return CreatedAtAction(nameof(GetAuthor), new { id = result.Data!.Id }, result.Data);
            return BadRequest(result.Error);
        }

        [HttpPost("me/register")]
        [Authorize]
        [SwaggerOperation(Summary = "Tự đăng ký làm tác giả", Description = "Yêu cầu đăng nhập. Tự động lấy thông tin từ Profile (Tên, Avatar) để tạo hồ sơ tác giả (Status = Pending).")]
        public async Task<IActionResult> RegisterAsAuthor([FromBody] RegisterAsAuthorCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [Authorize]
        [SwaggerOperation(Summary = "Cập nhật tác giả", Description = "Yêu cầu đăng nhập. Chỉ Admin hoặc người tạo tác giả mới được sửa.")]
        public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] UpdateAuthorCommand command)
        {
            command = command with { Id = id };

            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        [Authorize]
        [SwaggerOperation(Summary = "Xoá tác giả", Description = "Xoá mềm. Chỉ Admin hoặc người tạo tác giả mới được xoá.")]
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var result = await _mediator.Send(new DeleteAuthorCommand(id));
            if (result.IsSuccess) return NoContent();
            return BadRequest(result.Error);
        }

        /// <summary>
        /// [Admin Only] Duyệt hoặc Từ chối tác giả
        /// </summary>
        [HttpPatch("{id}/approve")]
        [Authorize(Policy = "CanApproveAuthor")]
        [SwaggerOperation(Summary = "[Admin] Duyệt tác giả", Description = "Yêu cầu quyền 'author.approve'. Cập nhật trạng thái duyệt/từ chối tác giả.")]
        public async Task<IActionResult> ApproveAuthor(Guid id, [FromBody] ApproveAuthorCommand command)
        {
            command = command with { Id = id };

            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
    }
}
