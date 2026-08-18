using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Reviews.Commands.DeleteNovelReview
{
    public class DeleteNovelReviewCommandHandler : IRequestHandler<DeleteNovelReviewCommand, Result<bool>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly INovelReviewRepo _reviewRepo;
        private readonly ICurrentUserContext _currentUser;

        public DeleteNovelReviewCommandHandler(INovelRepo novelRepo, ICurrentUserContext currentUserService, INovelReviewRepo reviewRepo)
        {
            _novelRepo = novelRepo;
            _currentUser = currentUserService;
            _reviewRepo = reviewRepo;
        }

        public async Task<Result<bool>> Handle(DeleteNovelReviewCommand request, CancellationToken cancellationToken)
        {
            var review = await _reviewRepo.GetByIdAsync(request.Id);
            if (review == null) return Result<bool>.Fail(new Error(ErrorCode.ReviewNotFound, "Review không tồn tại"));
            var novel = await _novelRepo.GetByIdAsync(review.NovelId);
            if (novel == null) return Result<bool>.Fail(new Error(ErrorCode.NovelNotFound, $"Không tìm thấy truyện có Id {review.NovelId}"));
            var userId = _currentUser.UserId;
            if (userId == null) return Result<bool>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));  
            if (userId != review.CreatedBy) return Result<bool>.Fail(new Error(ErrorCode.CantUpdateReviewOtherUser, "Không thể cập nhật đánh giá của người khác"));
            review.IsDeleted = true;
            novel.RemoveRating(review.Rating);
            var result = await _reviewRepo.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(result);
        }
    }
}

