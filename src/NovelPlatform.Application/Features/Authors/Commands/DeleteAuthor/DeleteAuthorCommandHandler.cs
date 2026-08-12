using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Constants;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.DeleteAuthor
{
    public class DeleteAuthorCommandHandler : IRequestHandler<DeleteAuthorCommand, Result<bool>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly INotificationService _notificationService;

        public DeleteAuthorCommandHandler(IAuthorRepo authorRepo, ICurrentUserContext currentUser, INotificationService notificationService)
        {
            _authorRepo = authorRepo;
            _currentUser = currentUser;
            _notificationService = notificationService;
        }

        public async Task<Result<bool>> Handle(DeleteAuthorCommand request, CancellationToken ct)
        {
            var author = await _authorRepo.GetByIdAsync(request.Id, ct);
            if(author == null) return Result<bool>.Fail(new Error(ErrorCode.AuthorNotFound, "Không tìm thấy tác giả."));
            var currentUserId = _currentUser.UserId;
            if (author.CreatedBy != currentUserId && !_currentUser.HasPermission(Permissions.Author.Edit))
            {
                return Result<bool>.Fail(new Error(ErrorCode.CantEditAuthor, "Bạn không có quyền sửa tác giả này."));
            }
            author.IsDeleted = true;
            await _authorRepo.SaveChangesAsync(ct);
            // thông báo cho người tạo tác giả
            await _notificationService.SendNotificationToUserAsync(author.CreatedBy!.Value, "Xóa tác giả", $"Tác giả {author.Name} đã bị xóa bởi admin.", NotificationType.Account, ct);
            return Result<bool>.Ok(true);
        }
    }
}
