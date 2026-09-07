using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Comments.Commands.UpdateComment
{
    public class UpdateCommentCommandHandler : IRequestHandler<UpdateCommentCommand, Result<bool>>
    {
        private readonly ICommentRepo _commentRepo;
        private readonly ICurrentUserContext _currentUserService;

        public UpdateCommentCommandHandler(ICommentRepo commentRepo, ICurrentUserContext currentUserService)
        {
            _commentRepo = commentRepo;
            _currentUserService = currentUserService;
        }

        public async Task<Result<bool>> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == null) return Result<bool>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var comment = await _commentRepo.GetByIdAsync(request.CommentId);
            if (comment == null) return Result<bool>.Fail(new Error(ErrorCode.CommentNotFound, "Comment không tồn tại"));
            if (comment.NovelId != request.NovelId) return Result<bool>.Fail(new Error(ErrorCode.CommentNotBelongToNovel, "Comment không thuộc tiểu thuyết này"));
            var hasPermission = comment.CreatedBy == userId || _currentUserService.HasPermission("comment.manage");
            if (!hasPermission) return Result<bool>.Fail(new Error(ErrorCode.UnAuthorized, "Không có quyền chỉnh sửa comment này"));
            comment.Content = request.Content;
            await _commentRepo.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(true);
        }
    }
}
