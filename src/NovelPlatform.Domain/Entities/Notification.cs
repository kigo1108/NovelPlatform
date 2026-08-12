using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Thông báo cho người dùng, có thể là thông báo hệ thống, thông báo về truyện mới, chương mới, v.v.
    /// </summary>
    public class Notification : FullAuditEntity
    {
        /// <summary>
        /// người dùng nhận thông báo
        /// </summary>
        public Guid UserId { get; set; }
        public User? User { get; set; }

        /// <summary>
        /// Tiêu đề của thông báo
        /// </summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>
        /// Nội dung thông báo
        /// </summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>
        /// Trạng thái đọc của thông báo
        /// </summary>
        public bool IsRead { get; set; } = false;
        /// <summary>
        /// Loại thông báo (hệ thống, truyện mới, chương mới, v.v.)
        /// </summary>
        public NotificationType NotificationType { get; set; } = NotificationType.Unknown;
    }
}
