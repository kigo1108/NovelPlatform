using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Quyền hệ thống — được hardcode trong backend dưới dạng string key.
    /// DB chỉ lưu để Admin quản lý và mapping vào Role.
    /// Format key: [resource].[action] — ví dụ: "novel.create", "chapter.publish", "user.ban"
    /// </summary>
    public class Permission : FullAuditEntity
    {
        /// <summary>Key định danh quyền, unique toàn hệ thống. VD: "novel.publish"</summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>Tên hiển thị thân thiện. VD: "Xuất bản truyện"</summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>Nhóm tài nguyên. VD: "novel", "chapter", "user"</summary>
        public string ResourceGroup { get; set; } = string.Empty;

        /// <summary>Mô tả chi tiết về quyền này</summary>
        public string? Description { get; set; }

        // Navigation
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
