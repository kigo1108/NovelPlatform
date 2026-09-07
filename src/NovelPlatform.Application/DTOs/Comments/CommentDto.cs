using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NovelPlatform.Application.DTOs.Comments
{
    public record CommentDto(
        Guid Id,
        Guid NovelId,
        Guid? ChapterId,
        Guid? ParentId,
        string Content,
        Guid? CreatedBy,
        DateTime CreatedDate,
        List<CommentDto>? Replies = null
    )
    {
        public static CommentDto MapToDto(Comment comment)
        {
            return new CommentDto(
                comment.Id,
                comment.NovelId,
                comment.ChapterId,
                comment.ParentId,
                comment.Content,
                comment.CreatedBy,
                comment.CreatedDate,
                comment.Replies?.Select(MapToDto).ToList()
            );
        }
    }
}
