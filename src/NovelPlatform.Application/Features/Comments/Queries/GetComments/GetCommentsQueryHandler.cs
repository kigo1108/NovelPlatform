using MediatR;
using NovelPlatform.Application.DTOs.Comments;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Comments.Queries.GetComments
{
    public class GetCommentsQueryHandler : IRequestHandler<GetCommentsQuery, Result<ResultPaging<CommentDto>>>
    {
        private readonly ICommentRepo _commentRepo;

        public GetCommentsQueryHandler(ICommentRepo commentRepo)
        {
            _commentRepo = commentRepo;
        }

        public async Task<Result<ResultPaging<CommentDto>>> Handle(GetCommentsQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _commentRepo.GetRootCommentsPagingAsync(request.NovelId, request.ChapterId, request.Page, request.PageSize, cancellationToken);
            var commentDtos = items.Select(c => CommentDto.MapToDto(c)).ToList();
            var pagingResult = new ResultPaging<CommentDto>().SetResponsePaging(commentDtos, totalCount, request.PageSize);
            return Result<ResultPaging<CommentDto>>.Ok(pagingResult);
        }
    }
}
