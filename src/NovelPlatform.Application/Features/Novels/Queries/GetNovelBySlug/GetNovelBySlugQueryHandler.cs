using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovelBySlug
{
    public class GetNovelBySlugQueryHandler : IRequestHandler<GetNovelBySlugQuery, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUser;

        public GetNovelBySlugQueryHandler(INovelRepo novelRepo, ICurrentUserContext currentUser)
        {
            _novelRepo = novelRepo;
            _currentUser = currentUser;
        }

        public async Task<Result<NovelDto>> Handle(GetNovelBySlugQuery request, CancellationToken cancellationToken)
        {
            var novel = await _novelRepo.GetBySlugAsync(request.Slug, cancellationToken);
            if (novel == null)
            {
                return Result<NovelDto>.Fail(new Error(ErrorCode.NotFound, "Không tìm thấy tiểu thuyết."));
            }
            if (novel.IsApproved == false)
            {
                var userId = _currentUser.UserId;
                if (userId == null) return Result<NovelDto>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));

                bool canManage = _currentUser.HasPermission("novel.manage") || _currentUser.HasPermission("novel.approve");
                if (novel.UploaderId != userId.Value && !canManage)
                {
                    return Result<NovelDto>.Fail(new Error(ErrorCode.CantReadInfoNovel, "Bạn không thể xem thông tin tiểu thuyết của người khác khi chưa được duyệt"));
                }
            }

            return Result<NovelDto>.Ok(NovelDto.MapToDto(novel));
        }
    }
}
