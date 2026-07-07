using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Files.Commands.DeleteFile;
using NovelPlatform.Application.Features.Files.Commands.UploadFile;
using NovelPlatform.Application.Features.Files.Queries.DownloadFile;
using NovelPlatform.Application.Features.Files.Queries.GetFile;
using NovelPlatform.Application.Features.Files.Queries.GetFiles;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Tags("3. Quản lý Tệp tin (Files)")]
    public class FilesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FilesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("upload")]
        [Authorize]
        [RequestSizeLimit(10 * 1024 * 1024)] // Giới hạn 10MB
        public async Task<IActionResult> UploadFile(IFormFile file, [FromForm] FileCategory category)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File không hợp lệ");

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userId = null;
            if (Guid.TryParse(userIdString, out var parsedUserId))
                userId = parsedUserId;

            using var stream = file.OpenReadStream();
            var command = new UploadFileCommand(
                FileStream: stream,
                FileName: file.FileName,
                ContentType: file.ContentType,
                Length: file.Length,
                Category: category,
                UploadedById: userId
            );

            var result = await _mediator.Send(command);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lấy danh sách tệp tin", Description = "Lấy danh sách các tệp tin đã upload kèm phân trang.")]
        public async Task<IActionResult> GetFiles([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] FileCategory? category = null)
        {
            var query = new GetFilesQuery(pageNumber, pageSize, category);
            var result = await _mediator.Send(query);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Lấy thông tin tệp tin", Description = "Lấy siêu dữ liệu (metadata) của tệp tin theo ID.")]
        public async Task<IActionResult> GetFileInfo(Guid id)
        {
            var query = new GetFileQuery(id);
            var result = await _mediator.Send(query);

            if (result.IsSuccess)
                return Ok(result);

            return NotFound(result);
        }

        [HttpGet("{id:guid}/download")]
        [SwaggerOperation(Summary = "Tải tệp tin", Description = "Tải file xuống máy (download).")]
        public async Task<IActionResult> DownloadFile(Guid id)
        {
            var query = new DownloadFileQuery(id);
            var result = await _mediator.Send(query);

            if (result.IsSuccess && result.Data != null)
            {
                return File(result.Data.Data, result.Data.ContentType, result.Data.FileName);
            }

            return NotFound(result);
        }

        [HttpGet("{id:guid}/preview")]
        [SwaggerOperation(Summary = "Xem trước tệp tin", Description = "Hiển thị trực tiếp nội dung tệp tin (ví dụ: ảnh) trên trình duyệt.")]
        public async Task<IActionResult> PreviewFile(Guid id)
        {
            var query = new DownloadFileQuery(id);
            var result = await _mediator.Send(query);

            if (result.IsSuccess && result.Data != null)
            {
                Response.Headers.CacheControl = "public, max-age=86400";
                Response.Headers.ContentDisposition = $"inline; filename=\"{result.Data.FileName}\"";
                return File(result.Data.Data, result.Data.ContentType);
            }

            return NotFound(result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userId = null;
            if (Guid.TryParse(userIdString, out var parsedUserId))
                userId = parsedUserId;

            var command = new DeleteFileCommand(id, userId);
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
