using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Novels.Commands.ApproveNovel;
using NovelPlatform.Application.Features.Novels.Commands.CreateNovel;
using NovelPlatform.Application.Features.Novels.Commands.DeleteNovel;
using NovelPlatform.Application.Features.Novels.Commands.UpdateNovel;
using NovelPlatform.Application.Features.Novels.Queries.GetNovelById;
using NovelPlatform.Application.Features.Novels.Queries.GetNovelBySlug;
using NovelPlatform.Application.Features.Novels.Queries.GetNovels;
using Swashbuckle.AspNetCore.Annotations;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Tags("5. Quản lý Tiểu thuyết (Novels)")]
    public class NovelsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NovelsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách tiểu thuyết mở", Description = "Lấy danh sách truyện mở có phân trang và tìm kiếm")]
        public async Task<IActionResult> GetNovelsPublic([FromQuery] GetNovelsPublicQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
        [Authorize(Policy = "RequireRootRole")]
        [HttpGet("admin")]
        [SwaggerOperation(Summary = "Lấy danh sách tiểu thuyết (Dành riêng cho Admin)", Description = "Admin Lấy danh sách truyện có phân trang và tìm kiếm")]
        public async Task<IActionResult> AdminGetNovels([FromQuery] GetAdminNovelsQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
        [HttpGet("me")]
        [SwaggerOperation(Summary = "Lấy danh sách tiểu thuyết của bản thân", Description = "Lấy danh sách truyện của bản thân có phân trang và tìm kiếm")]
        public async Task<IActionResult> GetMyNovels([FromQuery] GetMyNovelsQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }


        [HttpGet("{id}")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Xem chi tiết một truyện (theo ID)", Description = "Mặc định (ẩn) chỉ tác giả/admin mới xem được nếu chưa duyệt. Admin có thể xem toàn bộ.")]
        public async Task<IActionResult> GetNovelById(Guid id)
        {
            var result = await _mediator.Send(new GetNovelByIdQuery(id));
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }

        [HttpGet("slug/{slug}")]
        [AllowAnonymous]
        [SwaggerOperation(Summary = "Xem chi tiết một truyện (theo Slug)", Description = "Phục vụ SEO. Mặc định chỉ tác giả/admin mới xem được nếu chưa duyệt.")]
        public async Task<IActionResult> GetNovelBySlug(string slug)
        {
            var result = await _mediator.Send(new GetNovelBySlugQuery(slug));
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }

        [HttpPost]
        [Authorize]
        [SwaggerOperation(Summary = "Tạo tiểu thuyết mới", Description = "Yêu cầu đăng nhập. Tác giả của truyện phải ở trạng thái Approved.")]
        public async Task<IActionResult> CreateNovel([FromBody] CreateNovelCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return CreatedAtAction(nameof(GetNovelById), new { id = result.Data!.Id }, result.Data);
            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [Authorize]
        [SwaggerOperation(Summary = "Cập nhật tiểu thuyết", Description = "Yêu cầu đăng nhập. Chỉ người đăng truyện mới có quyền cập nhật.")]
        public async Task<IActionResult> UpdateNovel(Guid id, [FromBody] UpdateNovelCommand command)
        {
            command = command with { Id = id };

            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        [Authorize]
        [SwaggerOperation(Summary = "Xoá tiểu thuyết", Description = "Xoá mềm. Chỉ Admin hoặc người đăng truyện mới có quyền xoá.")]
        public async Task<IActionResult> DeleteNovel(Guid id)
        {
            var result = await _mediator.Send(new DeleteNovelCommand(id));
            if (result.IsSuccess) return NoContent();
            return BadRequest(result.Error);
        }

        /// <summary>
        /// [Admin Only] Duyệt hoặc Từ chối truyện
        /// </summary>
        [HttpPatch("{id}/approve")]
        [Authorize(Policy = "CanApproveNovel")]
        [SwaggerOperation(Summary = "[Admin] Duyệt tiểu thuyết", Description = "Yêu cầu quyền 'novel.approve'. Cập nhật trạng thái duyệt của truyện.")]
        public async Task<IActionResult> ApproveNovel(Guid id, [FromBody] ApproveNovelCommand command)
        {
            command = command with { Id = id };

            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
    }
}
