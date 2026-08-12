using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Commands.ApproveNovel
{
    public class ApproveNovelCommandHandler : IRequestHandler<ApproveNovelCommand, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly INotificationService _notificationService;

        public ApproveNovelCommandHandler(INovelRepo novelRepo, INotificationService notificationService)
        {
            _novelRepo = novelRepo;
            _notificationService = notificationService;
        }

        public async Task<Result<NovelDto>> Handle(ApproveNovelCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetByIdAsync(request.Id, ct);
            if (novel == null) {    return Result<NovelDto>.Fail(new Error(ErrorCode.NotFound, "Không tìm thấy tiểu thuyết.")); }
            novel.IsApproved = request.IsApproved;
            await _novelRepo.SaveChangesAsync(ct);
            var updatedNovel = await _novelRepo.GetNovelWithDetailsAsync(novel.Id, ct);
            await _notificationService.SendNotificationToUserAsync(novel.Author!.CreatedBy!.Value, "Tiểu thuyết đã được phê duyệt", $"Chúc mừng, truyện {novel.Title} của bạn đã được duyệt",
                NotificationType.Novel,ct);
            return Result<NovelDto>.Ok(NovelDto.MapToDto(updatedNovel!));
        }
    }
}
