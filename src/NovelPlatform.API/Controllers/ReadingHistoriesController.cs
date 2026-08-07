using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.ReadingHistories.Queries.GetMyReadingHistory;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class ReadingHistoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReadingHistoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyReadingHistory([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _mediator.Send(new GetMyReadingHistoryQuery(pageIndex, pageSize));
            return Ok(result);
        }
    }
}
