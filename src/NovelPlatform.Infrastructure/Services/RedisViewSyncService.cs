using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Services;

public interface IRedisViewSyncService
{
    Task<Dictionary<Guid, int>> GetAndResetViewsAsync();
}

public class RedisViewSyncService : IRedisViewSyncService
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;

    public RedisViewSyncService(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
    }

    public async Task<Dictionary<Guid, int>> GetAndResetViewsAsync()
    {

        var result = new Dictionary<Guid, int>();
        var db = _connectionMultiplexer.GetDatabase();

        var endPoint = _connectionMultiplexer.GetEndPoints();
        if (endPoint.Length == 0)
        {
            return result;
        }
        var server = _connectionMultiplexer.GetServer(endPoint[0]);
        var keys = server.Keys(pattern: "chapter:views:*").ToArray();
        if (!keys.Any()) return result;
        foreach ( var key in keys)
        {
            var keyStr = key.ToString();
            var rawGuid = keyStr.Replace("chapter:views:", "");
            if (Guid.TryParse(rawGuid, out var chapterId))
            {
                // Redis 5.0 trên Windows không hỗ trợ GETDEL, dùng Lua Script thay thế
                var luaScript = "local val = redis.call('GET', KEYS[1]) if val then redis.call('DEL', KEYS[1]) end return val";
                var viewValue = await db.ScriptEvaluateAsync(luaScript, new RedisKey[] { key });
                if (!viewValue.IsNull && int.TryParse(viewValue.ToString(), out var viewCount) && viewCount > 0)
                {
                    result[chapterId] = viewCount;
                }
            }
        }
        return result;
    }
}
