using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Chapters.Commands.CreateChapter;
using NovelPlatform.Application.Features.Chapters.Queries.GetChapterContent;
using System;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1")]
    [ApiController]
    [Tags("6. Quản lý Chương (Chapters)")]
    public class ChaptersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ChaptersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("novels/{novelId}/chapters")]
        [Authorize]
        [SwaggerOperation(Summary = "Thêm chương mới", Description = "Yêu cầu đăng nhập. Chỉ người đăng truyện mới có quyền thêm chương.")]
        public async Task<IActionResult> CreateChapter(Guid novelId, [FromBody] CreateChapterCommand command)
        {
            // Ép NovelId từ URL vào Command (nếu command chưa có) để tránh user truyền sai NovelId ở body
            var finalCommand = command with { NovelId = novelId };

            var result = await _mediator.Send(finalCommand);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpGet("chapters/{chapterId}/content")]
        [SwaggerOperation(Summary = "Đọc nội dung chương", Description = "Đọc nội dung text của chương. Tự động lấy từ Cache Redis nếu có.")]
        public async Task<IActionResult> GetChapterContent(Guid chapterId)
        {
            var result = await _mediator.Send(new GetChapterContentQuery(chapterId));
            if (result.IsSuccess)
            {
                return Ok(new { Content = result.Data });
            }
            return NotFound(result.Error);
        }
    }
}
