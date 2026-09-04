using NovelPlatform.Application.Interfaces;
using StackExchange.Redis;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDatabase _db;

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task<string?> GetAsync(string key, CancellationToken ct = default)
        {
            return await _db.StringGetAsync(key);
        }

        public async Task SetAsync(string key, string value, TimeSpan? expiry = null, CancellationToken ct = default)
        {
            if (expiry.HasValue)
            {
                await _db.StringSetAsync(key, value, expiry.Value);
            }
            else
            {
                await _db.StringSetAsync(key, value);
            }
        }

        public async Task IncrementAsync(string key, CancellationToken ct = default)
        {
            await _db.StringIncrementAsync(key);
        }

        public async Task RemoveAsync(string key, CancellationToken ct = default)
        {
            await _db.KeyDeleteAsync(key);
        }
    }
}
