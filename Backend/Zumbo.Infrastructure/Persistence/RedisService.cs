using System.Text.Json;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Zumbo.Infrastructure.Configuration;
using Zumbo.Infrastructure.Interfaces;

namespace Zumbo.Infrastructure.Persistence;

public class RedisService : IRedisService
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;

    public RedisService(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
    }

    public IDatabase GetDatabase() => _connectionMultiplexer.GetDatabase();
}
