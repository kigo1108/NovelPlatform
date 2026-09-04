using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Interfaces
{
    public interface ICacheService
    {
        Task<string?> GetAsync(string key, CancellationToken ct = default);
        Task SetAsync(string key, string value, TimeSpan? expiry = null, CancellationToken ct = default);
        Task IncrementAsync(string key, CancellationToken ct = default); // Dành cho bài toán đếm View sau này
        Task RemoveAsync(string key, CancellationToken ct = default);
    }
}
