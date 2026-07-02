using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Domain.Entities
{
    public class User : FullAuditEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // Navigation — thay thế cho trường Role cũ (string)
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
