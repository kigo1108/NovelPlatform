using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        // Endpoint Toggle Bookmark
        // Endpoint Get List Bookmarks
    }
}
