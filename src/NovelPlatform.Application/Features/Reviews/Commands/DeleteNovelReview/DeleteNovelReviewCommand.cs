using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Reviews.Commands.DeleteNovelReview
{
    public record DeleteNovelReviewCommand(Guid Id) : IRequest<Result<bool>>;
}

