using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.DTOs.Authors
{
    public record AuthorDto(
        Guid Id,
        string Name,
        string? Description,
        Guid? AvatarFileId,
        string? AvatarUrl,
        AuthorStatus Status,
        Guid? CreatedBy,
        DateTime CreatedDate,
        DateTime? UpdatedDate
    )
    {
        public static AuthorDto MapToDto(Author entity)
        {
            return new AuthorDto(
                Id: entity.Id,
                Name: entity.Name,
                Description: entity.Description,
                AvatarFileId: entity.AvatarFileId,
                AvatarUrl: entity.AvatarFileId.HasValue ? $"/api/v1/files/{entity.AvatarFileId}/preview" : null,
                Status: entity.Status,
                CreatedBy: entity.CreatedBy,
                CreatedDate: entity.CreatedDate,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
