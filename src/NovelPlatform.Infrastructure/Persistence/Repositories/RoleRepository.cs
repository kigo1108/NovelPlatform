using Microsoft.EntityFrameworkCore;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class RoleRepository : BaseRepository<Role>, IRoleRepo
    {
        public RoleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> IsNameExistsAsync(string name, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(r => r.Name == name, ct);
        }

        public async Task<bool> IsNameExistsAsync(string name, Guid excludeId, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(r => r.Name == name && r.Id != excludeId, ct);
        }

        public async Task<List<Role>> GetAllWithCountsAsync(CancellationToken ct = default)
        {
            return await _dbSet
                .Include(r => r.RolePermissions)
                .Include(r => r.UserRoles)
                .OrderBy(r => r.Name)
                .ToListAsync(ct);
        }

        public async Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbSet
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public async Task<List<Permission>> GetAllPermissionsAsync(CancellationToken ct = default)
        {
            return await _context.Permissions
                .OrderBy(p => p.ResourceGroup)
                .ThenBy(p => p.Key)
                .ToListAsync(ct);
        }

        public async Task<RolePermission?> GetRolePermissionAsync(Guid roleId, string permissionKey, CancellationToken ct = default)
        {
            return await _context.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionKey == permissionKey, ct);
        }

        public async Task<UserRole?> GetUserRoleAsync(Guid userId, Guid roleId, CancellationToken ct = default)
        {
            return await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, ct);
        }

        public async Task<UserPermission?> GetUserPermissionAsync(Guid userId, string permissionKey, CancellationToken ct = default)
        {
            return await _context.UserPermissions
                .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionKey == permissionKey, ct);
        }

        public async Task<bool> PermissionKeyExistsAsync(string permissionKey, CancellationToken ct = default)
        {
            return await _context.Permissions.AnyAsync(p => p.Key == permissionKey, ct);
        }

        public async Task AddRolePermissionAsync(RolePermission entity, CancellationToken ct = default)
        {
            await _context.RolePermissions.AddAsync(entity, ct);
        }

        public Task RemoveRolePermissionAsync(RolePermission entity, CancellationToken ct = default)
        {
            _context.RolePermissions.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task AddUserRoleAsync(UserRole entity, CancellationToken ct = default)
        {
            await _context.UserRoles.AddAsync(entity, ct);
        }

        public Task RemoveUserRoleAsync(UserRole entity, CancellationToken ct = default)
        {
            _context.UserRoles.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task AddUserPermissionAsync(UserPermission entity, CancellationToken ct = default)
        {
            await _context.UserPermissions.AddAsync(entity, ct);
        }

        public Task RemoveUserPermissionAsync(UserPermission entity, CancellationToken ct = default)
        {
            _context.UserPermissions.Remove(entity);
            return Task.CompletedTask;
        }
    }
}
