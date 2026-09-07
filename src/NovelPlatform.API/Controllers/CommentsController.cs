using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Comments.Commands.CreateComment;
using NovelPlatform.Application.Features.Comments.Queries.GetComments;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [ApiController]
    [Route("api/v1/novels/{novelId}/[controller]")]
    [Tags("8. Bình luận (Comments)")]
    public class CommentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CommentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách bình luận", Description = "Lấy danh sách bình luận dạng cây (có phân trang) cho Truyện hoặc Chương cụ thể.")]
        public async Task<IActionResult> GetComments(Guid novelId, [FromQuery] Guid? chapterId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new GetCommentsQuery(novelId, chapterId, page, pageSize));
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }

        [HttpPost]
        [Authorize]
        [SwaggerOperation(Summary = "Đăng bình luận mới", Description = "Đăng bình luận gốc hoặc trả lời (truyền ParentId).")]
        public async Task<IActionResult> CreateComment(Guid novelId, [FromBody] CreateCommentCommand command)
        {
            var finalCommand = command with { NovelId = novelId };
            var result = await _mediator.Send(finalCommand);
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }

        [HttpPut("{commentId}")]
        [Authorize]
        [SwaggerOperation(Summary = "Cập nhật bình luận", Description = "Sửa nội dung bình luận của chính mình.")]
        public async Task<IActionResult> UpdateComment(Guid novelId, Guid commentId, [FromBody] NovelPlatform.Application.Features.Comments.Commands.UpdateComment.UpdateCommentCommand command)
        {
            var finalCommand = command with { NovelId = novelId, CommentId = commentId };
            var result = await _mediator.Send(finalCommand);
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }

        [HttpDelete("{commentId}")]
        [Authorize]
        [SwaggerOperation(Summary = "Xoá bình luận", Description = "Xoá bình luận (người tạo hoặc Admin).")]
        public async Task<IActionResult> DeleteComment(Guid novelId, Guid commentId)
        {
            var result = await _mediator.Send(new NovelPlatform.Application.Features.Comments.Commands.DeleteComment.DeleteCommentCommand(novelId, commentId));
            if (!result.IsSuccess) return BadRequest(result.Error);
            return Ok(result.Data);
        }
    }
}
