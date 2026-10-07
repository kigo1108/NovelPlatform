using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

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
                var user = await _dbSet
                    .Include(x => x.AvatarFile) // Join bảng AvatarFile để lấy FilePath
                    .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

                if (user != null)
                {
                    result[id] = (user.DisplayName ?? "Người dùng ẩn danh", user.AvatarFileId, user.AvatarFile?.FilePath);
                }
            }

            return result;
        }
    }
}
