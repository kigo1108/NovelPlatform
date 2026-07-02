using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Nhóm quyền — Admin tự tạo theo nghiệp vụ.
    /// VD: "Tác giả cấp cao", "Moderator", "Biên tập viên"
    /// </summary>
    public class Role : FullAuditEntity
    {
        /// <summary>Tên vai trò. VD: "Senior Author"</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Mô tả vai trò</summary>
        public string? Description { get; set; }

        // Navigation
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
