using System;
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
                AvatarUrl: entity.AvatarFile != null ? $"/api/v1/files/{entity.AvatarFileId}/preview" : null,
                Status: entity.Status,
                CreatedDate: entity.CreatedDate,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
