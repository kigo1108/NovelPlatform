using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovelById
{
    public class GetNovelByIdQueryHandler : IRequestHandler<GetNovelByIdQuery, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetNovelByIdQueryHandler(INovelRepo novelRepo, ICurrentUserContext currentUserContext)
        {
            _novelRepo = novelRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<NovelDto>> Handle(GetNovelByIdQuery request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetNovelWithDetailsAsync(request.Id, ct);
            if (novel == null)
            {
                return Result<NovelDto>.Fail(new Error(ErrorCode.NotFound, "Không tìm thấy tiểu thuyết."));
            }
            if (novel.IsApproved == false)
            {
                var userId = _currentUserContext.UserId; 
                if (userId == null) return Result<NovelDto>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
                
                bool canManage = _currentUserContext.HasPermission("novel.manage") || _currentUserContext.HasPermission("novel.approve");
                if (novel.UploaderId != userId.Value && !canManage) 
                {
                    return Result<NovelDto>.Fail(new Error(ErrorCode.CantReadInfoNovel, "Bạn không thể xem thông tin tiểu thuyết của người khác khi chưa được duyệt"));
                }
            }

            return Result<NovelDto>.Ok(NovelDto.MapToDto(novel));
        }
    }
}
