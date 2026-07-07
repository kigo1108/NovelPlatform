using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using NovelPlatform.Application.Features.Users.DTOs;
using NovelPlatform.Application.Interfaces;

namespace NovelPlatform.Application.Features.Users.Commands.UpdateUserProfile
{
    public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Result<UserProfileDto>>
    {
        private readonly IUserRepo _userRepo;
        private readonly IUserProfileRepo _profileRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly IFileStorageRepo _fileStorageRepo;
        
        public UpdateUserProfileCommandHandler(IUserRepo userRepo, IUserProfileRepo profileRepo, ICurrentUserContext currentUser,
            IFileStorageRepo fileStorageRepo)
        {
            _userRepo = userRepo;
            _profileRepo = profileRepo;
            _currentUser = currentUser;
            _fileStorageRepo = fileStorageRepo;
        }

        public async Task<Result<UserProfileDto>> Handle(UpdateUserProfileCommand request, CancellationToken ct)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return Result<UserProfileDto>.Fail(new Error(ErrorCode.UnAuthorized, "Không tìm thấy thông tin đăng nhập."));
            }

            var user = await _userRepo.GetUserWithProfileAsync(userId.Value, ct);
            
            if (user == null) 
            {
                return Result<UserProfileDto>.Fail(new Error(ErrorCode.UserNotFound, "Người dùng không tồn tại"));
            }
            if (request.AvatarFileId.HasValue) {
                var exitstFile = await _fileStorageRepo.IsFileExistsAsync(request.AvatarFileId.Value, ct);
                if (!exitstFile) return Result<UserProfileDto>.Fail(new Error(ErrorCode.FileNotFound, "File không tồn tại"));
            }

            if (user.Profile == null)
            {
                user.Profile = new UserProfile
                {
                    UserId = userId.Value,
                    DisplayName = request.DisplayName ?? "Khách vãng lai",
                    AvatarFileId = request.AvatarFileId,
                    Bio = request.Bio
                };
                await _profileRepo.AddAsync(user.Profile, ct);
            }
            else
            {
                user.Profile.DisplayName = request.DisplayName ?? user.Profile.DisplayName;
                user.Profile.AvatarFileId = request.AvatarFileId ?? user.Profile.AvatarFileId;
                user.Profile.Bio = request.Bio ?? user.Profile.Bio;
            }
            
            await _userRepo.SaveChangesAsync(ct);
            var userProfileDto = UserProfileDto.MapToDto(user);

            return Result<UserProfileDto>.Ok(userProfileDto);
        }
    }
}
