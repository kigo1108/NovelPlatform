using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor
{
    public class ApproveAuthorCommandHandler : IRequestHandler<ApproveAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly INotificationService _notificationService;

        public ApproveAuthorCommandHandler(IAuthorRepo authorRepo, INotificationService notificationService)
        {
            _authorRepo = authorRepo;
            _notificationService = notificationService;
        }

        public async Task<Result<AuthorDto>> Handle(ApproveAuthorCommand request, CancellationToken ct)
        {
            var author = await _authorRepo.GetByIdAsync(request.Id, ct);
            if (author == null) return Result<AuthorDto>.Fail(new Error(ErrorCode.AuthorNotFound, "Không tìm thấy tác giả."));
            author.Status = request.Status;
            await _authorRepo.SaveChangesAsync(ct);
            // Gửi thông báo đến Người đăng kí tạo tác giả
            await _notificationService.SendNotificationToUserAsync(author.CreatedBy!.Value, "Xét duyệt tác giả", "Tác giả của bạn đã được xét duyệt.", NotificationType.Author, ct);
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(author));
        }
    }
}
