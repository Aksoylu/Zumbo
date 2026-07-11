using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zumbo.Infrastructure.Interfaces;

public interface IRedisService
{
    IDatabase GetDatabase();
}
