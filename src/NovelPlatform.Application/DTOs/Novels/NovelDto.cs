using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.DTOs.Novels
{
    public record NovelDto(
        Guid Id,
        string Title,
        string? Description,
        Guid AuthorId,
        string? AuthorName,
        Guid? CoverFileId,
        string? CoverUrl,
        int TotalViews,
        NovelStatus Status,
        NovelType Type,
        bool IsApproved,
        double AverageRating,
        int TotalReviews,
        int TotalChapters,
        Guid UploaderId,
        string? UploaderName,
        DateTime CreatedDate,
        DateTime? UpdatedDate
    )
    {
        public static NovelDto MapToDto(Novel entity)
        {
            return new NovelDto(
                Id: entity.Id,
                Title: entity.Title,
                Description: entity.Description,
                AuthorId: entity.AuthorId,
                AuthorName: entity.Author?.Name,
                CoverFileId: entity.CoverFileId,
                CoverUrl: entity.CoverFile != null ? $"/api/v1/files/{entity.CoverFileId}/preview" : null,
                TotalViews: entity.TotalViews,
                Status: entity.Status,
                Type: entity.Type,
                IsApproved: entity.IsApproved,
                AverageRating: entity.AverageRating,
                TotalReviews: entity.TotalReviews,
                TotalChapters: entity.TotalChapters,
                UploaderId: entity.UploaderId,
                UploaderName: entity.Uploader?.Profile?.DisplayName ?? entity.Uploader?.Username,
                CreatedDate: entity.CreatedDate,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
