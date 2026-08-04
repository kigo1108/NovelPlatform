using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Chapters.Commands.UnlockChapter;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    [Tags("6. Ví & Giao dịch (Wallets)")]
    public class WalletsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WalletsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public class UnlockChapterRequest
        {
            public Guid NovelId { get; set; }
        }

        [HttpPost("chapters/{chapterId}/unlock")]
        [SwaggerOperation(Summary = "Mua / Mở khóa chương truyện", Description = "Trừ tiền trong ví của người dùng. Trả về lỗi nếu không đủ số dư.")]
        public async Task<IActionResult> UnlockChapter(Guid chapterId, [FromBody] UnlockChapterRequest request)
        {
            var command = new UnlockChapterCommand(request.NovelId, chapterId);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
