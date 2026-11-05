using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Constants;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Commands.SendNovelCreatedNotification
{
    public class SendNovelCreatedNotificationCommandHandler: IRequestHandler<SendNovelCreatedNotificationCommand, Result>
    {
        private readonly INovelRepo _novelRepo;
        private readonly IUserRepo _userRepo;
        private readonly INotificationService _notificationService;
        public SendNovelCreatedNotificationCommandHandler(INovelRepo novelRepo, IUserRepo userRepo, INotificationService notificationService)
        {
            _novelRepo = novelRepo;
            _userRepo = userRepo;
            _notificationService = notificationService;
        }
        public async Task<Result> Handle(SendNovelCreatedNotificationCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetByIdAsync(request.NovelId, ct);
            if (novel == null) return Result.Fail(new Error(ErrorCode.NovelNotFound, "Không tìm thấy tiểu thuyết"));
            var authorId = novel.CreatedBy ?? novel.UploaderId;
            await _notificationService.SendNotificationToUserAsync(authorId, "Đăng ký đăng truyện thành công", "Bạn đã đăng ký đăng truyện thành công. Vui lòng chờ xét duyệt.", NotificationType.Novels, ct);
            var adminIds = await _userRepo.GetUserIdsByPermissionAsync(Permissions.Novel.Approve, ct);
            var targetAdminIds = adminIds.Where(id => id != authorId).ToList();
            if (targetAdminIds.Any())
            {
                await _notificationService.SendNotificationToUsersAsync(targetAdminIds, "Có truyện mới đăng ký", $"Truyện {novel.Title} vừa đăng ký. Vui lòng kiểm tra và xét duyệt.", NotificationType.Novel, ct);
            }
            return Result.Ok();
        }
    }
}
