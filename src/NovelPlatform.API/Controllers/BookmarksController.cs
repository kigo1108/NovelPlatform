using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelBookmark;
using NovelPlatform.Application.Features.Bookmarks.Queries.GetMyBookmarkedNovels;
using NovelPlatform.Application.Features.Bookmarks.Queries.IsStoryBookmarkedByUser;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/bookmarks")]
    [ApiController]
    [Authorize]
    public class BookmarksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookmarksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Bật/Tắt Bookmark truyện", Description = "Nếu chưa lưu thì sẽ lưu (bật thông báo). Nếu đã lưu thì sẽ đổi trạng thái nhận thông báo.")]
        public async Task<IActionResult> ToggleBookmark([FromBody] ToggleNovelBookmarkCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách tủ sách (truyện đã lưu)", Description = "Lấy danh sách các truyện mà user hiện tại đang theo dõi (có phân trang)")]
        public async Task<IActionResult> GetMyBookmarks([FromQuery] GetMyBookmarkedNovelsQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpPatch("novels/{novelId}/notifications")]
        [SwaggerOperation(Summary = "Bật/Tắt thông báo cho truyện đã lưu", Description = "Bật hoặc tắt chuông thông báo khi có chương mới. Truyện bắt buộc phải nằm trong tủ sách.")]
        public async Task<IActionResult> ToggleNotification(Guid novelId)
        {
            var command = new NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelNotification.ToogleNovelNotificationCommand(novelId);
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok();
            }
            return BadRequest(result.Error);
        }

        [HttpGet("novels/status")]
        [SwaggerOperation(Summary = "Xem người dùng đã lưu truyện hay chưa", Description = "Truyền vào useid để xem người dùng đã lưu truyện hay chưa.")]
        public async Task<IActionResult> IsNovelBookmarked([FromQuery] IsNovelBookmarkedByUserQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }
    }
}
