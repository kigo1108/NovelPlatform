using NovelPlatform.Domain.Common;

namespace NovelPlatform.Domain.Entities
{
    /// <summary>
    /// Bảng nối (junction table) giữa User và Role.
    /// Một User có thể được gán nhiều Role khác nhau.
    /// </summary>
    public class UserRole : FullAuditEntity
    {
        public System.Guid UserId { get; set; }
        public System.Guid RoleId { get; set; }

        // Navigation
        public User User { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}
