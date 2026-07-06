using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Novels.Commands.ApproveNovel;
using NovelPlatform.Application.Features.Novels.Commands.CreateNovel;
using NovelPlatform.Application.Features.Novels.Commands.DeleteNovel;
using NovelPlatform.Application.Features.Novels.Commands.UpdateNovel;
using NovelPlatform.Application.Features.Novels.Queries.GetNovelById;
using NovelPlatform.Application.Features.Novels.Queries.GetNovels;
using System;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NovelsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NovelsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetNovels([FromQuery] GetNovelsQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetNovel(Guid id)
        {
            var result = await _mediator.Send(new GetNovelByIdQuery(id));
            if (result.IsSuccess) return Ok(result.Data);
            return NotFound(result.Error);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateNovel([FromBody] CreateNovelCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return CreatedAtAction(nameof(GetNovel), new { id = result.Data.Id }, result.Data);
            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateNovel(Guid id, [FromBody] UpdateNovelCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID trong URL không khớp với ID trong thân yêu cầu.");
            }

            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        [Authorize]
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
        [Authorize]
        public async Task<IActionResult> ApproveNovel(Guid id, [FromBody] ApproveNovelCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID trong URL không khớp với ID trong thân yêu cầu.");
            }

            var result = await _mediator.Send(command);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
    }
}
