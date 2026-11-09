using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class UserProfileRepository : BaseRepository<UserProfile>, IUserProfileRepo
    {
        public UserProfileRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        }

        public async Task<Dictionary<Guid, (string UserName, Guid? AvatarId, string? AvatarFilePath)>> GetUserDictionaryByIdAsync(List<Guid> userIds, CancellationToken cancellationToken)
        {
            var result = new Dictionary<Guid, (string UserName, Guid? AvatarId, string? AvatarFilePath)>();

            if (userIds == null || !userIds.Any())
            {
                return result;
            }

            // WORKAROUND: Tránh xài .Contains() vì Provider Oracle MySQL bị lỗi Type Mapping với mảng Guid
            // Vì userIds ở đây được lấy từ 1 trang (Page) nên số lượng rất ít (tối đa 10 - 20 người)
            // Việc dùng vòng lặp Query từng người một sẽ không ảnh hưởng đến hiệu năng, mà lại triệt tiêu 100% con Bug của EF Core
            foreach (var id in userIds)
            {
                var profile = await _dbSet
                    .Include(x => x.User)
                    .Include(x => x.AvatarFile) // Join bảng AvatarFile để lấy FilePath
                    .FirstOrDefaultAsync(x => x.UserId == id || x.Id == id, cancellationToken);

                if (profile != null)
                {
                    var name = !string.IsNullOrWhiteSpace(profile.DisplayName)
                        ? profile.DisplayName
                        : (!string.IsNullOrWhiteSpace(profile.User?.Username) ? profile.User.Username : "Người dùng ẩn danh");

                    var avatarPath = profile.AvatarFileId.HasValue
                        ? $"/api/v1/files/{profile.AvatarFileId.Value}/preview"
                        : profile.AvatarFile?.FilePath;

                    result[id] = (name, profile.AvatarFileId, avatarPath);
                }
                else
                {
                    // Fallback sang bảng Users nếu người dùng chưa cập nhật UserProfile
                    var user = await _context.Set<User>().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
                    if (user != null)
                    {
                        var name = !string.IsNullOrWhiteSpace(user.Username) ? user.Username : "Người dùng ẩn danh";
                        result[id] = (name, null, null);
                    }
                }
            }

            return result;
        }

        public async Task<(List<UserProfile> Item, int TotalCount)> GetUsersPagingAsync(string? searchKeyWord, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            var query = _dbSet.AsNoTracking()
                .Include(u => u.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchKeyWord))
            {
                var pattern = $"%{searchKeyWord}%";

                query = query.Where(u =>
                    (u.DisplayName != null && EF.Functions.Like(u.DisplayName, pattern)) ||
                    (u.User != null && u.User.Email != null && EF.Functions.Like(u.User.Email, pattern)) ||
                    (u.User != null && u.User.Username != null && EF.Functions.Like(u.User.Username, pattern))
                );
            }
            var total = await query.CountAsync(ct).ConfigureAwait(false);
            var items = await query.OrderBy(u => u.CreatedDate).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);
            return (items, total);
        }
    }
}
