using NovelPlatform.Domain.Common;
using System.Collections.Generic;
using System.Security.AccessControl;

namespace NovelPlatform.Domain.Entities
{
    public class Genre : FullAuditEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid NovelGenreId { get; set; }
        public  ICollection<NovelGenre> NovelGenres { get; set; } = new List<NovelGenre>();

    }
}
