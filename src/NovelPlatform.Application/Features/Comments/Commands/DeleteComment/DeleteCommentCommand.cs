using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Comments.Commands.DeleteComment
{
    public record DeleteCommentCommand(Guid NovelId, Guid CommentId) : IRequest<Result<bool>>;
}
