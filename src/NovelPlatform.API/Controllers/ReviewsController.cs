using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using NovelPlatform.Application.Features.Reviews.Commands.CreateNovelReview;
using NovelPlatform.Application.Features.Reviews.Commands.UpdateNovelReview;
using NovelPlatform.Application.Features.Reviews.Commands.DeleteNovelReview;
using NovelPlatform.Application.Features.Reviews.Queries.GetNovelReviews;
using System;
using System.Threading.Tasks;
using System.Threading;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/novels")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReviewsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{novelId}/reviews")]
        public async Task<IActionResult> CreateReview(Guid novelId, [FromBody] CreateNovelReviewCommand command, CancellationToken cancellationToken)
        {
            var newCommand = command with { NovelId = novelId };
            var result = await _mediator.Send(newCommand);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        
        [AllowAnonymous]
        [HttpGet("{novelId}/reviews")]
        public async Task<IActionResult> GetReviews(Guid novelId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var query = new GetNovelReviewsQuery(novelId, pageNumber, pageSize);
            var result = await _mediator.Send(query, cancellationToken);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPut("{novelId}/reviews/{reviewId}")]
        public async Task<IActionResult> UpdateReview(Guid novelId, Guid reviewId, [FromBody] UpdateNovelReviewCommand command, CancellationToken cancellationToken)
        {
            var newCommand = command with { Id = reviewId };
            var result = await _mediator.Send(newCommand, cancellationToken);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpDelete("{novelId}/reviews/{reviewId}")]
        public async Task<IActionResult> DeleteReview(Guid novelId, Guid reviewId, CancellationToken cancellationToken)
        {
            var command = new DeleteNovelReviewCommand(reviewId);
            var result = await _mediator.Send(command, cancellationToken);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
