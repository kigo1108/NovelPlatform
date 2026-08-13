using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.DTOs.BookMark
{
    public record NovelBookmarkDto(
        Guid Id,
        Guid UserId,
        Guid NovelId,
        string NovelTitle,
        bool ReceiveNotification
    )
    {
    public static NovelBookmarkDto MapToDto(NovelBookmark enity, string novelTitle = "")
    {
        return new NovelBookmarkDto(
            Id: enity.Id,
            UserId: enity.UserId,
            NovelId: enity.NovelId,
            NovelTitle: novelTitle,
            ReceiveNotification: enity.ReceiveNotification
            );
    }
}
    
    
    
}
