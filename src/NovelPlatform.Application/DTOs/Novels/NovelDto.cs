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
        List<Guid>? GenreIds,
        List<string>? GenreNames,
        int TotalViews,
        NovelStatus Status,
        NovelType Type,
        bool IsApproved,
        string? RejectionReason,
        double AverageRating,
        int TotalReviews,
        int TotalChapters,
        int TotalBookmarks,
        string? LatestChapterTitle,
        int? LatestChapterNumber,
        DateTime? LatestChapterDate,
        string? Slug,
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
                GenreIds: entity.NovelGenres?.Select(x => x.GenreId).ToList(),
                GenreNames: entity.NovelGenres?.Select(x => x.Genre.Name).ToList(),
                TotalViews: entity.TotalViews,
                Status: entity.Status,
                Type: entity.Type,
                IsApproved: entity.IsApproved,
                RejectionReason: entity.RejectionReason,
                AverageRating: entity.AverageRating,
                TotalReviews: entity.TotalReviews,
                TotalChapters: entity.TotalChapters,
                TotalBookmarks: entity.TotalBookmarks,
                LatestChapterTitle: entity.LatestChapterTitle,
                LatestChapterNumber: entity.LatestChapterNumber,
                LatestChapterDate: entity.LatestChapterDate,
                Slug: entity.Slug,
                UploaderId: entity.UploaderId,
                UploaderName: entity.Uploader?.Profile?.DisplayName ?? entity.Uploader?.Username,
                CreatedDate: entity.CreatedDate,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
