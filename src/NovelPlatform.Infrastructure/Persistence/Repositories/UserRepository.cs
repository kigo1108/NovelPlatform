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
        => await _context.Users.FirstOrDefaultAsync(u => u.Username == userName, ct).ConfigureAwait(false);

        public async Task<bool> IsEmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => await _context.Users.AnyAsync(u => u.Email == email, cancellationToken).ConfigureAwait(false);

        public async Task<bool> IsUserNameExistsAsync(string userName, CancellationToken cancellationToken = default)
        => await _context.Users.AnyAsync(u => u.Username == userName, cancellationToken).ConfigureAwait(false);

        public async Task<List<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.PermissionKey)
                .Distinct()
                .ToListAsync(cancellationToken);
        }
    }
}
