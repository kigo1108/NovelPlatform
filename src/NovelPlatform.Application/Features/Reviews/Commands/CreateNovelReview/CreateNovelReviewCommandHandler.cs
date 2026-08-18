using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Reviews.Commands.CreateNovelReview
{
    public class CreateNovelReviewCommandHandler : IRequestHandler<CreateNovelReviewCommand, Result<Guid>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly INovelReviewRepo _reviewRepo;
        private readonly ICurrentUserContext _currentUserService;

        public CreateNovelReviewCommandHandler(INovelRepo novelRepo, ICurrentUserContext currentUserService, INovelReviewRepo reviewRepo)
        {
            _novelRepo = novelRepo;
            _currentUserService = currentUserService;
            _reviewRepo = reviewRepo;
        }

        public async Task<Result<Guid>> Handle(CreateNovelReviewCommand request, CancellationToken cancellationToken)
        {
            var novel = await _novelRepo.GetByIdAsync(request.NovelId);
            if (novel == null) return Result<Guid>.Fail(new Error(ErrorCode.NovelNotFound,$"Không tìm thấy truyện có Id {request.NovelId}"));
            var userId = _currentUserService.UserId;
            if (userId == null) return Result<Guid>.Fail(new Error(ErrorCode.UserNotLoggedIn, "Người dùng chưa đăng nhập"));
            var existsReview = await _reviewRepo.NovelReviewExistsAsync(request.NovelId,userId.Value,cancellationToken);
            if(existsReview) return Result<Guid>.Fail(new Error(ErrorCode.AlreadyReviewed, "Bạn đã đánh giá truyện này rồi"));
            var novelReview = new NovelReview
            {
                NovelId = request.NovelId,
                Content = request.Content,
                Rating = request.Rating,
            };
            await _reviewRepo.AddAsync(novelReview,cancellationToken);
            novel.UpdateRatingAndTotalReview(request.Rating);
            await _reviewRepo.SaveChangesAsync(cancellationToken);


            return Result<Guid>.Ok(novelReview.Id);
        }
    }
}

