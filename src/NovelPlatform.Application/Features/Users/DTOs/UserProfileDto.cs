using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.Features.Users.DTOs
{
    public record UserProfileDto(
        Guid UserId,
        string UserName,
        string UserEmail,
        string? DisplayName,
        string? AvatarUrl,
        string? Bio,
        DateTime? Created)
    {
        public static UserProfileDto MapToDto(User user) => new(
            UserId: user.Id,
            UserName: user.Username,
            UserEmail: user.Email,
            DisplayName: user.Profile?.DisplayName,
            AvatarUrl: user.Profile?.AvatarFileId != null ? $"/api/v1/files/{user.Profile.AvatarFileId}/preview" : null,
            Bio: user.Profile?.Bio,
            Created: user.CreatedDate
        );
    }
}
