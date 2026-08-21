using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.DTOs.BookMark
{
    public record NovelBookmarkDto(
        Guid Id,
        Guid UserId,
        Guid NovelId,
        NovelDto Novel,
        bool ReceiveNotification
    )
    {
        public static NovelBookmarkDto MapToDto(NovelBookmark entity, Novel novelEntity)
        {
            return new NovelBookmarkDto(
                Id: entity.Id,
                UserId: entity.UserId,
                NovelId: entity.NovelId,
                Novel: NovelDto.MapToDto(novelEntity),
                ReceiveNotification: entity.ReceiveNotification
            );
        }
    }
}
