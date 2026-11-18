using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories;

public interface IUserRepo : IBaseRepository<User>
{
    Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default);
    Task<bool> IsUserNameExistsAsync(string userName, CancellationToken ct = default);
    Task<bool> IsEmailExistsAsync(string email, CancellationToken ct = default);
    Task<List<string>> GetPermissionsAsync(Guid userId, CancellationToken ct = default);
    Task<List<string>> GetRolesAsync(Guid userId, CancellationToken ct = default);
    Task<User?> GetUserWithProfileAsync(Guid userId, CancellationToken ct = default);
    Task<List<Guid>> GetUserIdsByPermissionAsync(string permissionkey, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByEmailVerificationTokenAsync(string email,string token, CancellationToken ct = default);
    Task<User?> GetByPasswordResetTokenAsync(string email, string token, CancellationToken ct = default);
}
