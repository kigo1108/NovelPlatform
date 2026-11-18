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
            var rolePermissions = _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.PermissionKey);

            var userPermissions = _context.UserPermissions
                .Where(up => up.UserId == userId)
                .Select(up => up.PermissionKey);

            return await rolePermissions
                .Union(userPermissions)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<List<string>> GetRolesAsync(Guid userId, CancellationToken ct = default)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.Name)
                .ToListAsync(ct);
        }

        public async Task<User?> GetUserWithProfileAsync(Guid userId, CancellationToken ct = default)
        => await _dbSet
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

        public async Task<List<Guid>> GetUserIdsByRoleAsync(string roleName, CancellationToken ct = default)
        {
            return await _context.Set<UserRole>()
                .Include(ur => ur.Role)
                .Where(ur => ur.Role.Name == roleName)
                .Select(ur => ur.UserId)
                .ToListAsync(ct);
        }

        public async Task<List<Guid>> GetUserIdsByPermissionAsync(string permissionKey, CancellationToken ct = default)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.UserRoles.Any(ur => ur.Role.RolePermissions.Any(rp => rp.PermissionKey == permissionKey)) ||
                            u.UserPermissions.Any(up => up.PermissionKey == permissionKey))
                .Select(u => u.Id)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email, ct);
        }

        public async Task<User?> GetByEmailVerificationTokenAsync(string email,string token, CancellationToken ct = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.EmailVerificationToken == token && u.Email == email, ct);
        }

        public async Task<User?> GetByPasswordResetTokenAsync(string email,string token, CancellationToken ct = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.PasswordResetToken == token && u.Email== email, ct);
        }
    }
}
