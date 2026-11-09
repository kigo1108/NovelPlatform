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
        string? UserName = null,
        Guid? UserAvatarId = null,
        string? AvatarFilePath = null,
        bool IsAuthor = false,
        string? ReplyToUserName = null,
        Guid? ReplyToUserId = null,
        List<CommentDto>? Replies = null
    )
    {
        public static CommentDto MapToDto(
            Comment comment,
            Dictionary<Guid, (string UserName, Guid? AvatarId, string? AvatarFilePath)>? userDict = null,
            Guid? uploaderId = null,
            string? replyToUserName = null,
            Guid? replyToUserId = null)
        {
            string? userName = null;
            Guid? userAvatarId = null;
            string? avatarFilePath = null;
            bool isAuthor = false;

            if (comment.CreatedBy.HasValue)
            {
                if (userDict != null && userDict.TryGetValue(comment.CreatedBy.Value, out var userInfo))
                {
                    userName = userInfo.UserName;
                    userAvatarId = userInfo.AvatarId;
                    avatarFilePath = userInfo.AvatarFilePath;
                }

                if (uploaderId.HasValue && comment.CreatedBy.Value == uploaderId.Value)
                {
                    isAuthor = true;
                }
            }

            return new CommentDto(
                comment.Id,
                comment.NovelId,
                comment.ChapterId,
                comment.ParentId,
                comment.Content,
                comment.CreatedBy,
                comment.CreatedDate,
                userName,
                userAvatarId,
                avatarFilePath,
                isAuthor,
                replyToUserName,
                replyToUserId,
                comment.Replies?.Select(r => MapToDto(r, userDict, uploaderId, userName, comment.CreatedBy)).ToList()
            );
        }
    }
}
