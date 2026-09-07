using MediatR;
using NovelPlatform.Application.DTOs.Comments;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Comments.Queries.GetComments
{
    public record GetCommentsQuery(Guid NovelId, Guid? ChapterId, int Page = 1, int PageSize = 20) : IRequest<Result<ResultPaging<CommentDto>>>;
}
