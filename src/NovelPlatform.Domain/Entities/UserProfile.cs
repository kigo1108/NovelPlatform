using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class UserProfile : FullAuditEntity
    {
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public string DisplayName { get; set; } = string.Empty;
        public Guid? AvatarFileId { get; set; }
        public FileStorage? AvatarFile { get; set; }
        public string? Bio { get; set; }
    }
}
