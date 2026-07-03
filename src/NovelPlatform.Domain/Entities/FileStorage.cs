using System;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Tệp tin lưu trữ của hệ thống
    /// </summary>
    public class FileStorage : FullAuditEntity
    {
        public Guid? UploadedById { get; set; }
        
        /// <summary>
        /// Tên file gốc khi upload
        /// </summary>
        public string OriginalFileName { get; set; } = string.Empty;

        /// <summary>
        /// Tên file sau khi lưu trữ (có thể được đổi tên để tránh trùng, ex: guid.jpg)
        /// </summary>
        public string? StoredFileName { get; set; }

        /// <summary>
        /// Định dạng file (pdf, jpg, png, ...)
        /// </summary>
        public string Extension { get; set; } = string.Empty;

        /// <summary>
        /// Dung lượng file tính bằng bytes
        /// </summary>
        public long FileSize { get; set; } = 0;

        /// <summary>
        /// Đường dẫn tương đối từ StorageRoot hoặc URL nếu lưu cloud
        /// </summary>
        public string? FilePath { get; set; }

        /// <summary>
        /// Phân loại file (ảnh, cover truyện, v.v...)
        /// </summary>
        public FileCategory Category { get; set; }

        // Navigation
        public User? UploadedBy { get; set; }
    }
}
