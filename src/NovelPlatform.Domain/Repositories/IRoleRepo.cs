using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories
{
    public interface IRoleRepo : IBaseRepository<Role>
    {
        Task<bool> IsNameExistsAsync(string name, CancellationToken ct = default);
        Task<bool> IsNameExistsAsync(string name, Guid excludeId, CancellationToken ct = default);
        Task<List<Role>> GetAllWithCountsAsync(CancellationToken ct = default);
        Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken ct = default);
        Task<List<Permission>> GetAllPermissionsAsync(CancellationToken ct = default);
        Task<RolePermission?> GetRolePermissionAsync(Guid roleId, string permissionKey, CancellationToken ct = default);
        Task<UserRole?> GetUserRoleAsync(Guid userId, Guid roleId, CancellationToken ct = default);
        Task<UserPermission?> GetUserPermissionAsync(Guid userId, string permissionKey, CancellationToken ct = default);
        Task<bool> PermissionKeyExistsAsync(string permissionKey, CancellationToken ct = default);

        Task AddRolePermissionAsync(RolePermission entity, CancellationToken ct = default);
        Task RemoveRolePermissionAsync(RolePermission entity, CancellationToken ct = default);
        Task AddUserRoleAsync(UserRole entity, CancellationToken ct = default);
        Task RemoveUserRoleAsync(UserRole entity, CancellationToken ct = default);
        Task AddUserPermissionAsync(UserPermission entity, CancellationToken ct = default);
        Task RemoveUserPermissionAsync(UserPermission entity, CancellationToken ct = default);
    }
}
