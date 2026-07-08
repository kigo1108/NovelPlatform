using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class Novel : FullAuditEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        public Guid UploaderId { get; set; }
        public User? Uploader { get; set; }

        public Guid AuthorId { get; set; }
        public Author? Author { get; set; }

        public NovelType Type { get; set; }

        public Guid? CoverFileId { get; set; }
        public FileStorage? CoverFile { get; set; }

        public int TotalViews { get; set; } = 0;
        public NovelStatus Status { get; set; } = NovelStatus.Draft;
        
        // Cờ kiểm duyệt của Admin (Mặc định tạo ra là chưa duyệt)
        public bool IsApproved { get; set; } = false;

        public ICollection<Chapter> Chapters { get; set; } = new List<Chapter>();
    }
}
