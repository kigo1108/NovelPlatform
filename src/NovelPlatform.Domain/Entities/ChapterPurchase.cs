using System;

namespace NovelPlatform.Domain.Entities
{
    public class ChapterPurchase
    {
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public Guid ChapterId { get; set; }
        public Chapter? Chapter { get; set; }

        public decimal Price { get; set; }
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    }
}
