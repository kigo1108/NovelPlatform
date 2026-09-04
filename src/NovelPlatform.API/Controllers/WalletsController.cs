using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Chapters.Commands.UnlockChapter;
using NovelPlatform.Application.Features.Wallets.Queries.GetMyWallet;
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

        [HttpGet("me")]
        [SwaggerOperation(Summary = "Xem số dư ví của tôi", Description = "Lấy thông tin ví và số dư hiện tại của người dùng đang đăng nhập.")]
        public async Task<IActionResult> GetMyWallet()
        {
            var result = await _mediator.Send(new GetMyWalletQuery());
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }

        [HttpGet("transactions")]
        [SwaggerOperation(Summary = "Xem lịch sử giao dịch ví", Description = "Lấy danh sách các giao dịch (nạp tiền, mua chương...) có phân trang.")]
        public async Task<IActionResult> GetWalletTransactions([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new NovelPlatform.Application.Features.Wallets.Queries.GetWalletTransactions.GetWalletTransactionsQuery(pageNumber, pageSize));
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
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
