using NovelPlatform.Domain.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.Jobs
{
    public interface ISendChapterNotificationJob
    {
        Task ExecuteAsync(Guid chapterId);
    }

    public class SendChapterNotificationJob : ISendChapterNotificationJob
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly INovelBookmarkRepo _bookmarkRepo;
        private readonly INotificationService _notificationService;

        public SendChapterNotificationJob(IChapterRepo chapterRepo, INovelBookmarkRepo bookmarkRepo, INotificationService notificationService)
        {
            _chapterRepo = chapterRepo;
            _bookmarkRepo = bookmarkRepo;
            _notificationService = notificationService;
        }
        
        public async Task ExecuteAsync(Guid chapterId)
        {
            var chapter = await _chapterRepo.GetChapterWithNovelAsync(chapterId);
            if (chapter == null || chapter.Novel == null) return;
            var followerIds = await _bookmarkRepo.GetFollowerIdsAsync(chapter.NovelId);
            if (followerIds == null || !followerIds.Any()) return;
            string title = $"Chương mới: {chapter.Novel.Title}";
            string message = $"Chương {chapter.ChapterNumber} - {chapter.Title} vừa mới được tác giả xuất bản. Vào đọc ngay nào!";
            var chunks = followerIds.Chunk(500);
            foreach (var chunk in chunks)
            {
                var userIdsInChunk = chunk.ToList(); 

                await _notificationService.SendNotificationToUsersAsync(
                    userIdsInChunk, 
                    title, 
                    message, 
                    NotificationType.Chapter
                );
            }
        }
    }
}
