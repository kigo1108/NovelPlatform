using MediatR;
using NovelPlatform.Application.DTOs.Reviews;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Reviews.Queries.GetNovelReviews
{
    public record GetNovelReviewsQuery(Guid NovelId, int PageNumber = 1, int PageSize = 10) : IRequest<Result<ResultPaging<NovelReviewDto>>>;
}

