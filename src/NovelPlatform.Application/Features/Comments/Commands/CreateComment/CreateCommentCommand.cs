using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Comments.Commands.CreateComment
{
    public record CreateCommentCommand(Guid NovelId, Guid? ChapterId, string Content, Guid? ParentId) : IRequest<Result<Guid>>;
}

