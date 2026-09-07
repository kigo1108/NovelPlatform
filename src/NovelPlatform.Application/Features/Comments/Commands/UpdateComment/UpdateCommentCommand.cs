using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Text.Json.Serialization;

namespace NovelPlatform.Application.Features.Comments.Commands.UpdateComment
{
    public record UpdateCommentCommand(string Content) : IRequest<Result<bool>>
    {
        [JsonIgnore]
        public Guid NovelId { get; set; }
        [JsonIgnore]
        public Guid CommentId { get; set; }
    }
}
