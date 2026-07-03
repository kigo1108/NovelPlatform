using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using NovelPlatform.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepo
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.Username == userName, ct).ConfigureAwait(false);

        public async Task<bool> IsEmailExistsAsync(string email, CancellationToken ct = default)
        => await _dbSet.AnyAsync(u => u.Email == email, ct).ConfigureAwait(false);

        public async Task<bool> IsUserNameExistsAsync(string userName, CancellationToken ct = default)
        => await _dbSet.AnyAsync(u => u.Username == userName, ct).ConfigureAwait(false);

        public async Task<List<string>> GetPermissionsAsync(Guid userId, CancellationToken ct = default)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.PermissionKey)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<User?> GetUserWithProfileAsync(Guid userId, CancellationToken ct = default)
        => await _dbSet
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
    }
}
