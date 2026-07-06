using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Commands.ApproveNovel
{
    public class ApproveNovelCommandHandler : IRequestHandler<ApproveNovelCommand, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;

        public ApproveNovelCommandHandler(INovelRepo novelRepo)
        {
            _novelRepo = novelRepo;
        }

        public async Task<Result<NovelDto>> Handle(ApproveNovelCommand request, CancellationToken ct)
        {
            // TODO: Bạn viết logic ở đây
            // Gợi ý:
            // 1. GetByIdAsync kiểm tra Novel có tồn tại không
            // 2. novel.IsApproved = request.IsApproved;
            // 3. SaveChangesAsync
            // 4. Return Result<NovelDto>.Ok(NovelDto.MapToDto(novel))
            // Lưu ý: API này chỉ dành cho Admin (sẽ gắn [Authorize] ở Controller)
            throw new NotImplementedException();
        }
    }
}
