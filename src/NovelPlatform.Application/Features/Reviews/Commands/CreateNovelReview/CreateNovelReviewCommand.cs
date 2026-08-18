using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Reviews.Commands.CreateNovelReview
{
    public record CreateNovelReviewCommand(Guid NovelId, int Rating, string Content) : IRequest<Result<Guid>>;
}

