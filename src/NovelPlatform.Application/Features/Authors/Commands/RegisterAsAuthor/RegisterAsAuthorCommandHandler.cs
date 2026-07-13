using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.RegisterAsAuthor
{
    public class RegisterAsAuthorCommandHandler : IRequestHandler<RegisterAsAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly IUserProfileRepo _userProfileRepo;
        private readonly ICurrentUserContext _currentUser;

        public RegisterAsAuthorCommandHandler(
            IAuthorRepo authorRepo, 
            IUserProfileRepo userProfileRepo,
            ICurrentUserContext currentUser)
        {
            _authorRepo = authorRepo;
            _userProfileRepo = userProfileRepo;
            _currentUser = currentUser;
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

            var userProfile = await _userProfileRepo.GetByUserIdAsync(userId.Value, ct);
            if (userProfile == null)
            {
                return Result<AuthorDto>.Fail(new Error(ErrorCode.UserNotFound, "Không tìm thấy hồ sơ người dùng."));
            }

            var newAuthor = new Author
            {
                Id = userId.Value,
                Name = userProfile.DisplayName,
                Description = request.Description,
                AvatarFileId = userProfile.AvatarFileId,
                Status = AuthorStatus.Pending
            };

            await _authorRepo.AddAsync(newAuthor, ct);
            await _authorRepo.SaveChangesAsync(ct);

            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(newAuthor));
        }
    }
}
