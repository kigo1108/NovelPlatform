using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Application.Helpers;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class NovelRepository : BaseRepository<Novel>, INovelRepo
    {
        public NovelRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(a => a.Id == id, cancellationToken);
        }
        public async Task<(List<Novel> Items, int TotalCount)> GetNovelsPagingAsync(int pageNumber, int pageSize, Guid? authorId,Guid? CreateBy, NovelType? type, NovelStatus? status,bool? IsApproved, string? searchKeyword,Guid? genreId, NovelSortBy? sortBy = null, CancellationToken ct = default)
        {
            var query = _context.Set<Novel>()
                .Include(x => x.Author)
                .Include(x => x.CoverFile)
                .Include(x => x.NovelGenres).ThenInclude(ng => ng!.Genre)
                .Include(x => x.Uploader).ThenInclude(u => u!.Profile)
                .AsNoTracking();

            if (authorId.HasValue)
            {
                query = query.Where(x => x.AuthorId == authorId.Value);
            }
            if (CreateBy.HasValue)
            {
                query = query.Where(x => x.CreatedBy == CreateBy.Value);
            }
            if (type.HasValue)
            {
                query = query.Where(x => x.Type == type.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status);
            }

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                string keywordSlug = SlugHelper.GenerateSlug(searchKeyword);
                query = query.Where(x => x.Title.Contains(searchKeyword) || x.Author!.Name.Contains(searchKeyword) || x.Slug!.Contains(keywordSlug) ||x.Author.Slug!.Contains(keywordSlug));
            }
            if (IsApproved.HasValue)
            {
                query = query.Where(x => x.IsApproved == IsApproved);
            }
            if (genreId.HasValue)
            {
                query = query.Where(x => x.NovelGenres.Any(ng => ng.GenreId == genreId.Value));
            }
            if (sortBy.HasValue)
            {
                switch (sortBy.Value)
                {
                    case NovelSortBy.CreatedDateDesc:
                        query = query.OrderByDescending(x => x.CreatedDate);
                        break;
                    case NovelSortBy.TopViews:
                        query = query.OrderByDescending(x => x.TotalViews);
                        break;
                    case NovelSortBy.TopRating:
                        query = query.OrderByDescending(x => x.AverageRating);
                        break;
                    case NovelSortBy.LatestUpdated:
                        query = query.OrderByDescending(x => x.LatestChapterDate);
                        break;
                    case NovelSortBy.TotalBookmarks:
                        query = query.OrderByDescending(x => x.TotalBookmarks);
                        break;
                    default:
                        query = query.OrderByDescending(x => x.CreatedDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(x => x.CreatedDate);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query.Skip((pageNumber - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Novel?> GetNovelWithDetailsAsync(Guid id, CancellationToken ct = default)
        {
            return await _context.Set<Novel>()
                .Include(x => x.Author)
                .Include(x => x.CoverFile)
                .Include(x => x.NovelGenres)
                .ThenInclude(ng => ng.Genre)
                .Include(x => x.Uploader).ThenInclude(u => u!.Profile)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        }

        public async Task<Novel?> GetBySlugAsync(string slug, CancellationToken ct = default)
        {
            return await _context.Set<Novel>()
                .Include(x => x.Author)
                .Include(x => x.CoverFile)
                .Include(x => x.NovelGenres)
                .ThenInclude(ng => ng.Genre)
                .Include(x => x.Uploader).ThenInclude(u => u!.Profile)
                .FirstOrDefaultAsync(x => x.Slug == slug && !x.IsDeleted, ct);
        }

        public Task<bool> IsUploader(Guid NovelId, Guid UserId, CancellationToken ct = default)
        {
            return _dbSet.AnyAsync(n => n.Id == NovelId && n.CreatedBy == UserId, ct);
        }
    }
}


