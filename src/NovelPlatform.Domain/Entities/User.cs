 using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Domain.Entities
{
    public class User : FullAuditEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public System.DateTime? RefreshTokenExpiryTime { get; set; }

        // Navigation properties
        public UserProfile? Profile { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        
        public ICollection<Novel> UploadedNovels { get; set; } = new List<Novel>();
    }
}
