using System.Threading;
using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Application.Features.Users.DTOs;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Users.Queries.GetUserProfile
{
    public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, Result<UserProfileDto>>
    {
        private readonly IUserRepo _userRepo;
        public GetUserProfileQueryHandler(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<Result<UserProfileDto>> Handle(GetUserProfileQuery request, CancellationToken ct)
        {
            var user = await _userRepo.GetUserWithProfileAsync(request.UserId, ct);
            if (user == null) return Result<UserProfileDto>.Fail(new Error(ErrorCode.UserNotFound, "Người dùng không tồn tại"));

            var userProfileDto = UserProfileDto.MapToDto(user);

            return Result<UserProfileDto>.Ok(userProfileDto);
        }
    }
}
