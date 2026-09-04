using System;

namespace NovelPlatform.Domain.Entities
{
    public class NovelGenre
    {
        public Guid NovelId { get; set; }
        public Novel Novel { get; set; }
        public Guid GenreId { get; set; }
        public Genre Genre { get; set; }
    }
}
