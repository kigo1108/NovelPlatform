using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.DTOs.ReadingHistorys
{
    public record ReadingHistoryDto(
         Guid NovelId,
         string? NovelTitle,
         string? NovelSlug,
         string? CoverUrl,
         Guid LastChapterId,
         string? LastChapterTitle,
         int? LastChapterNumber,
         DateTime? UpdatedDate
    )
    {
        public static ReadingHistoryDto MapToDto(ReadingHistory entity)
        {
            return new ReadingHistoryDto
            (
                NovelId: entity.NovelId,
                NovelTitle: entity.Novel?.Title,
                NovelSlug: entity.Novel?.Slug,
                CoverUrl: entity.Novel?.CoverFileId != null ? $"/api/v1/files/{entity.Novel.CoverFileId}/preview" : null,
                LastChapterId: entity.LastChapterId,
                LastChapterTitle: entity.LastChapter?.Title,
                LastChapterNumber: entity.LastChapter?.ChapterNumber,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
