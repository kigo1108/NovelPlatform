using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.DTOs.Reviews
{
    public record NovelReviewDto(
        Guid Id,
        Guid NovelId,
        Guid UserId,
        string UserName,
        Guid? UserAvatarId,
        string? AvatarFilePath,
        int Rating,
        string Content,
        DateTime CreatedDate
    )
    {
        
        public static NovelReviewDto MapToDto(NovelReview entity, string userName, Guid? userAvatarId, string? AvatarFilePath)
        {
            return new NovelReviewDto(
                Id: entity.Id,
                NovelId: entity.NovelId,
                UserId: entity.CreatedBy.GetValueOrDefault(),
                UserName: userName,
                UserAvatarId: userAvatarId,
                AvatarFilePath: AvatarFilePath,
                Rating: entity.Rating,
                Content: entity.Content,
                CreatedDate: entity.CreatedDate
            );
        }
    }
}
