using MediatR;
using NovelPlatform.Application.DTOs.Comments;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Comments.Queries.GetComments
{
    public class GetCommentsQueryHandler : IRequestHandler<GetCommentsQuery, Result<ResultPaging<CommentDto>>>
    {
        private readonly ICommentRepo _commentRepo;
        private readonly IUserProfileRepo _userProfileRepo;
        private readonly INovelRepo _novelRepo;

        public GetCommentsQueryHandler(
            ICommentRepo commentRepo,
            IUserProfileRepo userProfileRepo,
            INovelRepo novelRepo)
        {
            _commentRepo = commentRepo;
            _userProfileRepo = userProfileRepo;
            _novelRepo = novelRepo;
        }

        public async Task<Result<ResultPaging<CommentDto>>> Handle(GetCommentsQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _commentRepo.GetRootCommentsPagingAsync(
                request.NovelId,
                request.ChapterId,
                request.Page,
                request.PageSize,
                cancellationToken);

            var novel = await _novelRepo.GetByIdAsync(request.NovelId, cancellationToken);
            var uploaderId = novel?.UploaderId;

            var userIds = new HashSet<Guid>();
            void CollectUserIds(IEnumerable<Comment> comments)
            {
                foreach (var c in comments)
                {
                    if (c.CreatedBy.HasValue)
                    {
                        userIds.Add(c.CreatedBy.Value);
                    }
                    if (c.Replies != null && c.Replies.Any())
                    {
                        CollectUserIds(c.Replies);
                    }
                }
            }
            CollectUserIds(items);

            Dictionary<Guid, (string UserName, Guid? AvatarId, string? AvatarFilePath)>? userDict = null;
            if (userIds.Any())
            {
                userDict = await _userProfileRepo.GetUserDictionaryByIdAsync(userIds.ToList(), cancellationToken);
            }

            var commentDtos = items.Select(c => CommentDto.MapToDto(c, userDict, uploaderId)).ToList();
            var pagingResult = new ResultPaging<CommentDto>().SetResponsePaging(commentDtos, totalCount, request.PageSize);
            return Result<ResultPaging<CommentDto>>.Ok(pagingResult);
        }
    }
}
