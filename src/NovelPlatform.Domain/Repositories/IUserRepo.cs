using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Domain.Repositories;

public interface IUserRepo : IBaseRepository<User>
{
    Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
    Task<bool> IsUserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
    Task<bool> IsEmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<List<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
}
