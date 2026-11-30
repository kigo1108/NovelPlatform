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
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.RegisterAsAuthor
{
    public class RegisterAsAuthorCommandHandler : IRequestHandler<RegisterAsAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly IUserProfileRepo _userProfileRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly INotificationService _notificationService;
        private readonly IUserRepo _userRepo;

        public RegisterAsAuthorCommandHandler(
            IAuthorRepo authorRepo, 
            IUserProfileRepo userProfileRepo,
            ICurrentUserContext currentUser,
            INotificationService notificationService,
            IUserRepo userRepo)
        {
            _authorRepo = authorRepo;
            _userProfileRepo = userProfileRepo;
            _currentUser = currentUser;
            _notificationService = notificationService;
            _userRepo = userRepo;
        }

        public async Task<Result<AuthorDto>> Handle(RegisterAsAuthorCommand request, CancellationToken ct)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
                return Result<AuthorDto>.Fail(new Error(ErrorCode.UnAuthorized, "Bạn cần đăng nhập để thực hiện chức năng này."));

            var existingAuthor = await _authorRepo.GetByIdAsync(userId.Value, ct);
            if (existingAuthor != null)
            {
                return Result<AuthorDto>.Fail(new Error(ErrorCode.AuthorNameExists, "Bạn đã tạo hồ sơ tác giả trên hệ thống rồi. Vui lòng chờ duyệt hoặc sử dụng hồ sơ hiện tại."));
            }

            var user = await _userRepo.GetByIdAsync(userId.Value, ct);
            if (user == null)
            {
                return Result<AuthorDto>.Fail(new Error(ErrorCode.UserNotFound, "Không tìm thấy người dùng."));
            }

            var userProfile = await _userProfileRepo.GetByUserIdAsync(userId.Value, ct);

            var authorName = !string.IsNullOrWhiteSpace(request.Name)
                ? request.Name.Trim()
                : (!string.IsNullOrWhiteSpace(userProfile?.DisplayName)
                    ? userProfile.DisplayName.Trim()
                    : user.Username);

            var slug = SlugHelper.GenerateSlug(authorName);
            var duplicateAuthors = await _authorRepo.FindAsync(
                a => a.Name == authorName || (!string.IsNullOrEmpty(slug) && a.Slug == slug),
                ct);
            if (duplicateAuthors.Any())
            {
                return Result<AuthorDto>.Fail(new Error(ErrorCode.AuthorNameExists, "Tên tác giả đã tồn tại trên hệ thống."));
            }

            var newAuthor = new Author
            {
                Id = userId.Value,
                Name = authorName,
                Description = request.Description,
                AvatarFileId = userProfile?.AvatarFileId,
                Status = AuthorStatus.Pending,
                Slug = slug
            };

            await _authorRepo.AddAsync(newAuthor, ct);
            await _authorRepo.SaveChangesAsync(ct);
            // Gửi thông báo đăng kí tác giả
            await _notificationService.SendNotificationToUserAsync(newAuthor.CreatedBy ?? userId.Value, "Đăng ký tác giả thành công", "Bạn đã đăng ký tác giả thành công. Vui lòng chờ xét duyệt.", NotificationType.Author, ct);
            var adminIds = await _userRepo.GetUserIdsByPermissionAsync(Permissions.Author.Approve, ct);
            await _notificationService.SendNotificationToUsersAsync(adminIds, "Có tác giả mới đăng ký", $"Tác giả {newAuthor.Name} vừa đăng ký. Vui lòng kiểm tra và xét duyệt.", NotificationType.Account, ct);
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(newAuthor));
        }
    }
}
