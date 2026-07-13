using Microsoft.AspNetCore.Http;

namespace NovelPlatform.API.Models.Chapters
{
    public class BulkUploadEpubRequest
    {
        public IFormFile EpubFile { get; set; } = null!;
        public decimal PricePerChapter { get; set; }
    }
}
