using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Notifications.Queries.GetMyNotification;
using NovelPlatform.Application.Features.Notifications.Queries.GetUnreadNotificationCount;
using NovelPlatform.Application.Features.Notifications.Commands.MarkNotificationAsRead;
using NovelPlatform.Application.Features.Notifications.Commands.MarkAllNotificationsAsRead;
using System;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Http.HttpResults;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NotificationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("me")]
        [SwaggerOperation(Summary = "Lấy danh sách thông báo", Description = "Lấy danh sách thông báo của bản thân có phân trang")]
        public async Task<IActionResult> GetMyNotifications([FromQuery]GetMyNotificationQuery query)
        {
            var result = await _mediator.Send(query);
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }


        // GET /api/v1/notifications/unread-count
        [HttpGet("me/unread-count")]
        [SwaggerOperation(Summary = "Lấy số lượng thông báo chưa đọc", Description = "Lấy số lượng thông báo chưa đọc của bản thân")]
        public async Task<IActionResult> GetUnReadCount()
        {
            var result = await _mediator.Send(new GetUnreadNotificationCountQuery());
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }

        // PATCH /api/v1/notifications/{id}/read
        [HttpPatch("{id}/read")]
        [SwaggerOperation(Summary = "Đánh dấu 1 thông báo là đã đọc", Description = "Đánh dấu đọc 1 thông báo theo Id")]
        public async Task<IActionResult> MarkReadNotification(Guid Id)
        {
            var result = await _mediator.Send(new MarkNotificationAsReadCommand(Id));
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result.Error);
        }

        // PATCH /api/v1/notifications/read-all
        [HttpPatch("me/read-all")]
        [SwaggerOperation(Summary = "Đánh dấu tất cả thông báo là đã đọc", Description = "Đánh dấu đọc tất cả thông báo của bản thân")]
        public async Task<IActionResult> MarkAllReadNotification()
        {
            var result = await _mediator.Send(new MarkAllNotificationsAsReadCommand());
            if (result.IsSuccess) return Ok(result.Data);
            return BadRequest(result.Error);
        }
    }
}
