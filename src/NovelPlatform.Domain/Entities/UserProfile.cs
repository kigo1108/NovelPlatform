using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class UserProfile : FullAuditEntity
    {
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public string DisplayName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
    }
}
