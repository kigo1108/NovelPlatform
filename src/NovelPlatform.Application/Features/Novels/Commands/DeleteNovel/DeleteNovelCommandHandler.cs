using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Commands.DeleteNovel
{
    public class DeleteNovelCommandHandler : IRequestHandler<DeleteNovelCommand, Result<bool>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUser;

        public DeleteNovelCommandHandler(INovelRepo novelRepo, ICurrentUserContext currentUser)
        {
            _novelRepo = novelRepo;
            _currentUser = currentUser;
        }

        public async Task<Result<bool>> Handle(DeleteNovelCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetByIdAsync(request.Id, ct);
            if (novel == null)
            {
                return Result<bool>.Fail(new Error(ErrorCode.NovelNotFound, "Không tìm thấy tiểu thuyết."));
            }

            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return Result<bool>.Fail(new Error(ErrorCode.CantEditNovel, "Bạn không có quyền xoá truyện của người khác."));
            }

            bool canManage = _currentUser.HasPermission("novel.manage") || _currentUser.HasPermission("novel.approve");
            if (novel.UploaderId != userId.Value && !canManage)
            {
                return Result<bool>.Fail(new Error(ErrorCode.CantEditNovel, "Bạn không có quyền xoá truyện của người khác."));
            }

            novel.IsDeleted = true;
            await _novelRepo.SaveChangesAsync(ct);

            return Result<bool>.Ok(true);
        }
    }
}
