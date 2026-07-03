using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.Features.Users.DTOs
{
    public class UserProfileDto
    {
        // Gợi ý: Thêm các properties Id, Username, Email, DisplayName, AvatarUrl, Bio, Roles, CreatedDate, etc.
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public DateTime? Created { get; set; }

        public static UserProfileDto MapToDto(User user) => new()
        {
            UserId = user.Id,
            UserName = user.Username,
            UserEmail = user.Email,
            DisplayName = user.Profile?.DisplayName,
            AvatarUrl = user.Profile?.AvatarFileId != null ? $"/api/v1/files/{user.Profile.AvatarFileId}/preview" : null,
            Bio = user.Profile?.Bio,
            Created = user.CreatedDate,
        };
    }
}
