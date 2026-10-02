using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Genres.Commands.CreateGenre;
using NovelPlatform.Application.Features.Genres.Commands.DeleteGenre;
using NovelPlatform.Application.Features.Genres.Commands.UpdateGenre;
using NovelPlatform.Application.Features.Genres.Queries.GetAllGenres;
using Swashbuckle.AspNetCore.Annotations;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/genres")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GenresController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách tất cả thể loại", Description = "Không cần phân trang")]
        public async Task<IActionResult> GetAllGenres()
        {
            var result = await _mediator.Send(new GetAllGenresQuery());
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPost]
        [Authorize(Policy = "CanManageNovel")]
        [SwaggerOperation(Summary = "Tạo thể loại mới (Admin)")]
        public async Task<IActionResult> CreateGenre([FromBody] CreateGenreCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "CanManageNovel")]
        [SwaggerOperation(Summary = "Cập nhật thể loại (Admin)")]
        public async Task<IActionResult> UpdateGenre(System.Guid id, [FromBody] UpdateGenreCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok();
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "CanManageNovel")]
        [SwaggerOperation(Summary = "Xoá thể loại (Admin)")]
        public async Task<IActionResult> DeleteGenre(System.Guid id)
        {
            var result = await _mediator.Send(new DeleteGenreCommand(id));
            if (result.IsSuccess) return Ok();
            return BadRequest(result.Error);
        }
    }
}
