using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Helpers;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Constants;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.CreateAuthor
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly IFileStorageRepo _fileStorageRepo;
        private readonly INotificationService _notificationService;
        private readonly IUserRepo _userRepo;

        public CreateAuthorCommandHandler(IAuthorRepo authorRepo, ICurrentUserContext currentUser,
            IFileStorageRepo fileStorageRepo, INotificationService notificationService, IUserRepo userRepo)
        {
            _authorRepo = authorRepo;
            _currentUser = currentUser;
            _fileStorageRepo = fileStorageRepo;
            _notificationService = notificationService;
            _userRepo = userRepo;
        }

        public async Task<Result<AuthorDto>> Handle(CreateAuthorCommand request, CancellationToken ct)
        {
            if (request.AvatarFileId.HasValue)
            {
                var existsFile = await _fileStorageRepo.IsFileExistsAsync(request.AvatarFileId.Value, ct);
                if (!existsFile)
                {
                    return Result<AuthorDto>.Fail(new Error(ErrorCode.FileNotFound, "File Avatar không tồn tại."));
                }
            }
            var newAuthor = new Author
            {
                Name = request.Name,
                Description = request.Description,
                AvatarFileId = request.AvatarFileId,
                Status = AuthorStatus.Pending,
            };
            newAuthor.Slug = SlugHelper.GenerateSlug(request.Name);
            await _authorRepo.AddAsync(newAuthor, ct);
            await _authorRepo.SaveChangesAsync(ct);

            // Gửi thông báo đăng kí tác giả
            await _notificationService.SendNotificationToUserAsync(newAuthor.CreatedBy!.Value, "Đăng ký tác giả thành công", "Bạn đã đăng ký tác giả thành công. Vui lòng chờ xét duyệt.",NotificationType.Account, ct);
            var adminIds = await _userRepo.GetUserIdsByPermissionAsync(Permissions.Author.Approve, ct);
            await _notificationService.SendNotificationToUsersAsync(adminIds, "Có tác giả mới đăng ký", $"Tác giả {newAuthor.Name} vừa đăng ký. Vui lòng kiểm tra và xét duyệt.", NotificationType.Account, ct);
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(newAuthor));
        }
    }
}
