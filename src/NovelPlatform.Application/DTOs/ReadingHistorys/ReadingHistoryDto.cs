using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.DTOs.ReadingHistorys
{
    public record ReadingHistoryDto(
         Guid NovelId,
         string? NovelTitle,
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
                LastChapterId: entity.LastChapterId,
                LastChapterTitle: entity.LastChapter?.Title,
                LastChapterNumber: entity.LastChapter?.ChapterNumber,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
