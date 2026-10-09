using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.DTOs.Chapters
{
    public record ChapterDto(
        Guid Id,
        Guid NovelId,
        string? NovelTitle,
        int ChapterNumber,
        string Title,
        int WordCount,
        ChapterStatus Status,
        int Views,
        decimal Price,
        DateTime CreatedDate
    )
    {
        public bool IsPurchased { get; set; }
        public bool IsLocked => Price > 0 && !IsPurchased;
        public Guid? PreviousChapterId { get; set; }
        public Guid? NextChapterId { get; set; }

        public static ChapterDto MapToDto(Chapter entity, string novelTitle = "")
        {
            return new ChapterDto(
                Id: entity.Id,
                NovelId: entity.NovelId,
                NovelTitle: novelTitle,
                ChapterNumber: entity.ChapterNumber,
                Title: entity.Title,
                WordCount: entity.WordCount,
                Status: entity.Status,
                Views: entity.Views,
                Price: entity.Price,
                CreatedDate: entity.CreatedDate
            );
        }
    }
}
