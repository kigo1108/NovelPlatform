using NovelPlatform.Application.Features.Chapters.Commands.BulkUnpublishChapters;
using NovelPlatform.Application.Features.Chapters.Commands.BulkDeleteChapters;
using NovelPlatform.Application.Features.Chapters.Commands.BulkPublishChapters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.API.Models.Chapters;
using NovelPlatform.Application.Features.Chapters.Commands.BulkUploadEpub;
using NovelPlatform.Application.Features.Chapters.Commands.BulkUploadTxt;
using NovelPlatform.Application.Features.Chapters.Commands.CreateChapter;
using NovelPlatform.Application.Features.Chapters.Queries.GetChapterById;
using NovelPlatform.Application.Features.Chapters.Queries.GetChapterContent;
using NovelPlatform.Application.Features.Chapters.Queries.GetChaptersByNovel;
using NovelPlatform.Application.Features.Chapters.Commands.PublishChapter;
using Swashbuckle.AspNetCore.Annotations;
using NovelPlatform.Application.Features.Chapters.Commands.ScheduleChapter;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.API.Controllers
{
    [Route("api/v1")]
    [ApiController]
    [Tags("6. Quản lý Chương (Chapters)")]
    public class ChaptersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ChaptersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("novels/{novelId}/chapters")]
        [Authorize]
        [SwaggerOperation(Summary = "Thêm chương mới (Nhập chữ)", Description = "Sử dụng JSON Body. Dành cho việc nhập chữ trực tiếp từ Editor của Frontend.")]
        public async Task<IActionResult> CreateChapter(Guid novelId, [FromBody] CreateChapterCommand command)
        {
            var finalCommand = command with { NovelId = novelId };
            var result = await _mediator.Send(finalCommand);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpPost("novels/{novelId}/chapters/upload")]
        [Authorize]
        [SwaggerOperation(Summary = "Thêm chương mới (Upload File)", Description = "Hỗ trợ upload file .txt để khỏi bị lỗi JSON. Dành cho Swagger hoặc chức năng Upload File trên Frontend.")]
        public async Task<IActionResult> UploadChapter(Guid novelId, [FromForm] CreateChapterWithFileRequest request)
        {
            
            string finalContent = string.Empty;
            if (request.FileContent != null && request.FileContent.Length > 0)
            {
                using (var reader = new StreamReader(request.FileContent.OpenReadStream()))
                {
                    finalContent = reader.ReadToEnd();
                }

            }

            var command = new CreateChapterCommand(novelId, request.ChapterNumber, request.Title, request.Price, finalContent);
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpPost("novels/{novelId}/chapters/upload-epub-bulk")]
        [Authorize]
        [SwaggerOperation(Summary = "Thêm chương hàng loạt bằng EPUB", Description = "Tải lên 1 file EPUB nguyên bản. Hệ thống sẽ tự động tách từng chương và lưu vào DB.")]
        public async Task<IActionResult> UploadEpubBulk(Guid novelId, [FromForm] BulkUploadEpubRequest request)
        {
            if (request.EpubFile == null || request.EpubFile.Length == 0)
            {
                return BadRequest("Vui lòng tải lên file EPUB hợp lệ.");
            }

            using var memoryStream = new MemoryStream();
            await request.EpubFile.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();

            var command = new BulkUploadEpubCommand(novelId, fileBytes, request.PricePerChapter);
            var result = await _mediator.Send(command);
            
            if (result.IsSuccess)
            {
                return Ok(new { Message = $"Đã bóc tách và thêm thành công {result.Data} chương!" });
            }
                        return BadRequest(result.Error);
        }

        [HttpPost("novels/{novelId}/chapters/upload-txt-bulk")]
        [Authorize]
        [SwaggerOperation(Summary = "Thêm chương hàng loạt bằng file TXT", Description = "Tải lên 1 file .txt chứa nhiều chương. Hệ thống sẽ tự động tách từng chương dựa trên mẫu 'Chương [số]' và lưu trữ.")]
        public async Task<IActionResult> UploadTxtBulk(Guid novelId, [FromForm] BulkUploadTxtRequest request)
        {
            if (request.TxtFile == null || request.TxtFile.Length == 0)
            {
                return BadRequest("Vui lòng tải lên file TXT hợp lệ.");
            }

            string textContent;
            using (var reader = new StreamReader(request.TxtFile.OpenReadStream(), System.Text.Encoding.UTF8))
            {
                textContent = await reader.ReadToEndAsync();
            }

            var command = new BulkUploadTxtCommand(novelId, textContent, request.PricePerChapter);
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(new { Message = $"Đã bóc tách và thêm thành công {result.Data} chương!" });
            }
            return BadRequest(result.Error);
        }


        [HttpGet("novels/{novelId}/chapters")]
        [SwaggerOperation(Summary = "Lấy danh sách chương của truyện", Description = "Trả về danh sách các chương đã xuất bản (Published), hỗ trợ phân trang.")]
        public async Task<IActionResult> GetChaptersByNovel(Guid novelId, [FromQuery] string? keyword, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] ChapterStatus? status = ChapterStatus.Published, [FromQuery] bool isAscending = true)
        {
            var query = new GetChaptersByNovelQuery(novelId, keyword, page, pageSize, status, isAscending);
            var result = await _mediator.Send(query);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpGet("novels/{novelId}/chapters/{chapterId}")]
        [SwaggerOperation(Summary = "Lấy thông tin chi tiết 1 chương", Description = "Lấy thông tin metadata của chương (tên, giá tiền, số lượt xem...). Không bao gồm nội dung chữ.")]
        public async Task<IActionResult> GetChapterById(Guid novelId, Guid chapterId)
        {
            var result = await _mediator.Send(new GetChapterByIdQuery(chapterId));
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return NotFound(result.Error);
        }

        [HttpGet("chapters/{chapterId}/content")]
        [SwaggerOperation(Summary = "Đọc nội dung chương", Description = "Đọc nội dung text của chương. Tự động lấy từ Cache Redis nếu có. Mỗi lần gọi API sẽ tự động tăng 1 lượt xem.")]
        public async Task<IActionResult> GetChapterContent(Guid chapterId)
        {
            var result = await _mediator.Send(new GetChapterContentQuery(chapterId));
            if (result.IsSuccess)
            {
                return Ok(new { Content = result.Data });
            }
            return NotFound(result.Error);
        }

        [HttpPatch("chapters/{chapterId}/publish")]
        [Authorize]
        [SwaggerOperation(Summary = "Xuất bản chương", Description = "Chuyển chương từ nháp (Draft) sang xuất bản (Published). Nếu có truyền DateTime thì sẽ lên lịch hẹn giờ xuất bản.")]
        public async Task<IActionResult> PublishChapter(Guid chapterId, [FromBody] DateTime? scheduledDate)
        {
            if (scheduledDate.HasValue)
            {
                var result = await _mediator.Send(new ScheduleChapterCommand(chapterId, scheduledDate.Value));
                if (result.IsSuccess)
                {
                    return Ok();
                }
                return BadRequest(result.Error);
            }
            else
            {
                var result = await _mediator.Send(new PublishChapterCommand(chapterId));
                if (result.IsSuccess)
                {
                    return Ok();
                }
                return BadRequest(result.Error);
            }
        }

        [HttpDelete("chapters/{chapterId}")]
        [Authorize]
        [SwaggerOperation(Summary = "Xoá chương", Description = "Xoá mềm một chương. Nếu chương đang Published thì sẽ giảm bộ đếm của truyện.")]
        public async Task<IActionResult> DeleteChapter(Guid chapterId)
        {
            var command = new NovelPlatform.Application.Features.Chapters.Commands.DeleteChapter.DeleteChapterCommand(chapterId);
            var result = await _mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok();
            }
            return BadRequest(result.Error);
        }

        [HttpPut("novels/{novelId}/chapters/{chapterId}")]
        [Authorize]
        [SwaggerOperation(Summary = "Cập nhật chương", Description = "Cập nhật tiêu đề, nội dung hoặc giá của chương.")]
        public async Task<IActionResult> UpdateChapter(Guid novelId, Guid chapterId, [FromBody] NovelPlatform.Application.Features.Chapters.Commands.UpdateChapter.UpdateChapterCommand command)
        {
            var finalCommand = command with { NovelId = novelId, ChapterId = chapterId };
            var result = await _mediator.Send(finalCommand);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Error);
        }

        [HttpPatch("novels/{novelId}/chapters/bulk-publish")]
        [Authorize]
        [SwaggerOperation(Summary = "Xuất bản chương hàng loạt", Description = "Xuất bản hoặc lên lịch hẹn giờ cho nhiều chương cùng lúc.")]
        public async Task<IActionResult> BulkPublishChapters(Guid novelId, [FromBody] BulkPublishChaptersRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest("Danh sách chương xuất bản không được để trống.");
            }

            var items = request.Items
                .Select(x => new BulkPublishChapterItem(x.ChapterId, x.ScheduledDate))
                .ToList();

            var command = new BulkPublishChaptersCommand(novelId, items);
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok();
            }

            return BadRequest(result.Error);
        }

        [HttpDelete("novels/{novelId}/chapters/bulk-delete")]
        [Authorize]
        [SwaggerOperation(Summary = "Xoá chương hàng loạt", Description = "Xoá mềm nhiều chương cùng lúc. Tự động cập nhật lại tổng số chương và chương mới nhất của truyện.")]
        public async Task<IActionResult> BulkDeleteChapters(Guid novelId, [FromBody] BulkDeleteChaptersRequest request)
        {
            if (request.ChapterIds == null || request.ChapterIds.Count == 0)
            {
                return BadRequest("Danh sách chương cần xoá không được để trống.");
            }

            var command = new BulkDeleteChaptersCommand(novelId, request.ChapterIds);
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok();
            }

            return BadRequest(result.Error);
        }

        [HttpPatch("novels/{novelId}/chapters/bulk-unpublish")]
        [Authorize]
        [SwaggerOperation(Summary = "Thu hồi xuất bản chương hàng loạt", Description = "Chuyển các chương đã xuất bản hoặc đã lên lịch hẹn giờ về trạng thái nháp (Draft).")]
        public async Task<IActionResult> BulkUnpublishChapters(Guid novelId, [FromBody] BulkUnpublishChaptersRequest request)
        {
            if (request.ChapterIds == null || request.ChapterIds.Count == 0)
            {
                return BadRequest("Danh sách chương cần thu hồi không được để trống.");
            }

            var command = new BulkUnpublishChaptersCommand(novelId, request.ChapterIds);
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok();
            }

            return BadRequest(result.Error);
        }
    }
}
