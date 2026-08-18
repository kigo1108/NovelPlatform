using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Reviews.Commands.UpdateNovelReview
{
    public record UpdateNovelReviewCommand(Guid Id, int Rating, string Content) : IRequest<Result<bool>>;
}

