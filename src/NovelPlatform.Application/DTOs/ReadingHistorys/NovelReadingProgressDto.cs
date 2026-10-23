using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.DTOs.ReadingHistorys
{
    public record NovelReadingProgressDto
    (
        Guid LastChapterId,
        string? LastChapterTitle,
        int? LastChapterNumber,
        DateTime? UpdatedDate
    )
    { public static NovelReadingProgressDto MapToDto(ReadingHistory entity)
        {
            return new NovelReadingProgressDto
            (
                LastChapterId: entity.LastChapterId,
                LastChapterTitle: entity.LastChapter?.Title,
                LastChapterNumber: entity.LastChapter?.ChapterNumber,
                UpdatedDate: entity.UpdatedDate
            );
        }
    }
}
