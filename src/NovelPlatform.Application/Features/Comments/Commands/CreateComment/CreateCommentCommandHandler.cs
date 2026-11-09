using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Comments.Commands.CreateComment
{
    public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, Result<Guid>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly IChapterRepo _chapterRepo;
        private readonly ICommentRepo _commentRepo;
        private readonly ICurrentUserContext _currentUserService;

        public CreateCommentCommandHandler(
            INovelRepo novelRepo, 
            IChapterRepo chapterRepo, 
            ICommentRepo commentRepo,
            ICurrentUserContext currentUserService)
        {
            _novelRepo = novelRepo;
            _chapterRepo = chapterRepo;
            _commentRepo = commentRepo;
            _currentUserService = currentUserService;
        }

        public async Task<Result<Guid>> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == null) return Result<Guid>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Bạn phải đăng nhập để thực hiện chức năng này"));
            var novel = await _novelRepo.ExistsAsync(request.NovelId, cancellationToken);
            if (!novel) return Result<Guid>.Fail(new Error(ErrorCode.NovelNotFound, "Truyện không tồn tại"));
            if (request.ChapterId.HasValue)
            {
                var chapterExists = await _chapterRepo.ExistsAsync(request.ChapterId.Value, cancellationToken);
                if (!chapterExists) return Result<Guid>.Fail(new Error(ErrorCode.ChapterNotFound, "Chương không tồn tại"));
            }
            Guid? targetParentId = null;
            if (request.ParentId.HasValue)
            {
                var parentComment = await _commentRepo.GetParentCommentAsync(request.ParentId.Value, request.NovelId, request.ChapterId, cancellationToken);
                if (parentComment == null) return Result<Guid>.Fail(new Error(ErrorCode.CommentNotFound, "Bình luận cha không tồn tại"));
                targetParentId = parentComment.ParentId ?? parentComment.Id;
            }
            var comment = new Comment
            {
                NovelId = request.NovelId,
                ChapterId = request.ChapterId,
                ParentId = targetParentId,
                Content = request.Content,
            };
            await _commentRepo.AddAsync(comment, cancellationToken);
            await _commentRepo.SaveChangesAsync(cancellationToken);
            return Result<Guid>.Ok(comment.Id);
        }
    }
}

