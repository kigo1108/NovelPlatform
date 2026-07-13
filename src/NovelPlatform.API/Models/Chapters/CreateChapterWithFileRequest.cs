using Microsoft.AspNetCore.Http;

namespace NovelPlatform.API.Models.Chapters
{
    public class CreateChapterWithFileRequest
    {
        public int ChapterNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        
        // Chỉ hỗ trợ upload file .txt
        public IFormFile? FileContent { get; set; }
    }
}
