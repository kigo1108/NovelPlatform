using NovelPlatform.Domain.Common;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Gán Permission trực tiếp cho User (không qua Role).
    /// Dùng cho trường hợp ngoại lệ: cùng Role nhưng khác quyền.
    /// </summary>
    public class UserPermission : FullAuditEntity
    {
        public System.Guid UserId { get; set; }

        /// <summary>
        /// Permission Key gán riêng cho User.
        /// VD: "novel.approve", "author.approve"
        /// </summary>
        public string PermissionKey { get; set; } = string.Empty;

        // Navigation
        public User User { get; set; } = null!;
    }
}
