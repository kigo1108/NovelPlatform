using MediatR;
using NovelPlatform.Application.DTOs.Reviews;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Reviews.Queries.GetNovelReviews
{
    public class GetNovelReviewsQueryHandler : IRequestHandler<GetNovelReviewsQuery, Result<ResultPaging<NovelReviewDto>>>
    {
        private readonly INovelReviewRepo _reviewRepo;
        private readonly IUserProfileRepo _userProfileRepo;
        public GetNovelReviewsQueryHandler(INovelReviewRepo reviewRepo, IUserProfileRepo userProfileRepo)
        {
            _reviewRepo = reviewRepo;
            _userProfileRepo = userProfileRepo;
        }
        public async Task<Result<ResultPaging<NovelReviewDto>>> Handle(GetNovelReviewsQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _reviewRepo.GetPageNovelReviewByNovelAsync(request.NovelId, request.PageNumber, request.PageSize, cancellationToken);
            var userIds = items.Where(x => x.CreatedBy.HasValue)
                .Select(x => x.CreatedBy!.Value)
                .Distinct()
                .ToList();

            var userDict = await _userProfileRepo.GetUserDictionaryByIdAsync(userIds);
            var dtoList = items.Select(x =>
            {
                string userName = "Người dùng ẩn danh";
                Guid? userAvatarId = null;
                string? avatarFilePath = null;
                if (x.CreatedBy.HasValue && userDict.TryGetValue(x.CreatedBy.Value, out var userInfo))
                {
                    userName = userInfo.UserName ?? "Người dùng ẩn danh";
                    userAvatarId = userInfo.AvatarId;
                    avatarFilePath = userInfo.AvatarFilePath;
                }
                return NovelReviewDto.MapToDto(x, userName, userAvatarId, avatarFilePath);

            }).ToList();
            var pagingResult = new ResultPaging<NovelReviewDto>().SetResponsePaging(dtoList, totalCount, request.PageSize);
            return Result<ResultPaging<NovelReviewDto>>.Ok(pagingResult);
        }
    }
}

