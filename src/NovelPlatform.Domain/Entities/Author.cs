using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Domain.Entities
{
    public class Author : FullAuditEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        public Guid? AvatarFileId { get; set; }
        public FileStorage? AvatarFile { get; set; }
        
        public AuthorStatus Status { get; set; } = AuthorStatus.Pending; 
        public string? Slug { get; set; }

        public ICollection<Novel> Novels { get; set; } = new List<Novel>();
    }
}
