using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Domain.Entities
{
    public class Novel : FullAuditEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        public Guid UploaderId { get; set; }
        public User? Uploader { get; set; }

        public Guid AuthorId { get; set; }
        public Author? Author { get; set; }

        public NovelType Type { get; set; }
        public Guid NovelGenreId { get; set; }
        public ICollection<NovelGenre> NovelGenres { get; set; } = new List<NovelGenre>();
        public Guid? CoverFileId { get; set; }
        public FileStorage? CoverFile { get; set; }

        public int TotalViews { get; set; } = 0;
        public NovelStatus Status { get; set; } = NovelStatus.Draft;
        
        // Cờ kiểm duyệt của Admin (Mặc định tạo ra là chưa duyệt)
        public bool IsApproved { get; set; } = false;
        public string? RejectionReason { get; set; }

        public string? Slug { get; set; }

        // Thống kê đếm (Aggregate properties)
        public double AverageRating { get; private set; } = 0;
        public int TotalReviews { get; private set; } = 0;
        public int TotalChapters { get; private set; } = 0;
        public int TotalBookmarks { get; private set; } = 0;

        // Caching thông tin chương mới nhất
        public string? LatestChapterTitle { get; private set; }
        public int? LatestChapterNumber { get; private set; }
        public DateTime? LatestChapterDate { get; private set; }

        // Domain Methods
        public void IncrementChapterCount(int count = 1)
        {
            if (count > 0)
            {
                TotalChapters += count;
            }
        }

        public void DecrementChapterCount(int count = 1)
        {
            if (TotalChapters > 0)
                TotalChapters -= Math.Min(count, TotalChapters);
        }

        public void IncrementBookmark()
        {
            TotalBookmarks++;
        }

        public void DecrementBookmark()
        {
            if (TotalBookmarks > 0)
                TotalBookmarks--;
        }

        public void UpdateLatestChapter(string title, int chapterNumber, DateTime date)
        {
            LatestChapterTitle = title;
            LatestChapterNumber = chapterNumber;
            LatestChapterDate = date;
        }

        public ICollection<Chapter> Chapters { get; set; } = new List<Chapter>();
        public ICollection<NovelReview> Reviews { get; set; } = new List<NovelReview>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public void UpdateRatingAndTotalReview(int newRating)
        {
            double newAverage = ((AverageRating * TotalReviews) + newRating) / (double)(TotalReviews + 1);
            AverageRating = Math.Round(newAverage, 2);
            TotalReviews++;
        }
        public void UpdateExistingRating(int oldRating, int newRating)
        {
            if (TotalReviews == 0) return;
            double newAverage = ((AverageRating * TotalReviews) - oldRating + newRating) / (double)TotalReviews;
            AverageRating = Math.Round(newAverage, 2);
        }
        public void RemoveRating(int oldRating)
        {
            if (TotalReviews <= 1)
            {
                AverageRating = 0;
                TotalReviews = 0;
                return;
            }
            double newAverage = ((AverageRating * TotalReviews) - oldRating) / (double)(TotalReviews - 1);
            AverageRating = Math.Round(newAverage, 2);
            TotalReviews--;
        }
    }

   
}
