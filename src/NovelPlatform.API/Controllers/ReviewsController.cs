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
        public async Task<IActionResult> CreateReview(Guid novelId, [FromBody] NovelPlatform.Application.DTOs.Reviews.CreateNovelReviewRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateNovelReviewCommand(novelId, request.Rating, request.Content);
            var result = await _mediator.Send(command);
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
        public async Task<IActionResult> UpdateReview(Guid novelId, Guid reviewId, [FromBody] NovelPlatform.Application.DTOs.Reviews.UpdateNovelReviewRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateNovelReviewCommand(reviewId, request.Rating, request.Content);
            var result = await _mediator.Send(command, cancellationToken);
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
