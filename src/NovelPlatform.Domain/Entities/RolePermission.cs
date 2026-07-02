using NovelPlatform.Domain.Common;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Bảng nối (junction table) giữa Role và Permission.
    /// Một Role có thể có nhiều Permission.
    /// </summary>
    public class RolePermission : FullAuditEntity
    {
        public System.Guid RoleId { get; set; }

        /// <summary>
        /// Lưu trực tiếp Permission Key (string) thay vì FK đến bảng Permission.
        /// Giúp truy vấn nhanh và không phụ thuộc vào Permission table khi build JWT Claims.
        /// VD: "novel.publish", "chapter.delete"
        /// </summary>
        public string PermissionKey { get; set; } = string.Empty;

        // Navigation
        public Role Role { get; set; } = null!;
    }
}
