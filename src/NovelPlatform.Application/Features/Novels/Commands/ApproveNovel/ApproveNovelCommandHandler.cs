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
            var novel = await _novelRepo.GetByIdAsync(request.Id, ct);
            if (novel == null) {    return Result<NovelDto>.Fail(new Error(ErrorCode.NotFound, "Không tìm thấy tiểu thuyết.")); }
            novel.IsApproved = request.IsApproved;
            await _novelRepo.SaveChangesAsync(ct);
            var updatedNovel = await _novelRepo.GetNovelWithDetailsAsync(novel.Id, ct);
            return Result<NovelDto>.Ok(NovelDto.MapToDto(updatedNovel!));
        }
    }
}
