using Microsoft.AspNetCore.Http;

namespace NovelPlatform.API.Models.Chapters
{
    public class BulkUploadTxtRequest
    {
        public IFormFile TxtFile { get; set; } = null!;
        public decimal PricePerChapter { get; set; } = 0;
    }
}
