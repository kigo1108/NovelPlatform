using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor;
using NovelPlatform.Application.Features.Authors.Commands.CreateAuthor;
using NovelPlatform.Application.Features.Authors.Commands.DeleteAuthor;
using NovelPlatform.Application.Features.Authors.Commands.UpdateAuthor;
using NovelPlatform.Application.Features.Authors.Queries.GetAuthorById;
using NovelPlatform.Application.Features.Authors.Queries.GetAuthors;
using System;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthorsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors([FromQuery] GetAuthorsQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthor(Guid id)
        {
            var result = await _mediator.Send(new GetAuthorByIdQuery(id));
            if (result.IsSuccess) return Ok(result.Data);
            return NotFound(result.Error);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorCommand command)
        {
            var result = await _mediator.Send(command);
            if (result.IsSuccess) return CreatedAtAction(nameof(GetAuthor), new { id = result.Data!.Id }, result.Data);
            return BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] UpdateAuthorCommand command)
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
        [Authorize]
        public async Task<IActionResult> ApproveAuthor(Guid id, [FromBody] ApproveAuthorCommand command)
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
