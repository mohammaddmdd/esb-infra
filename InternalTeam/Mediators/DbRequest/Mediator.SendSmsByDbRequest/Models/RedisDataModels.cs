using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace Mediator.SendSmsByDbRequest.Models
{
    public class RedisData : EsbCacheItemModel
    {
        public static EsbCacheItemModel Create(string key, string value, TimeSpan expireTime)
        {
            return new EsbCacheItemModel
            {
                CacheKey = key,
                ExpireTime = expireTime,
                EsbCacheItem = new EsbCacheItem{ CacheDateTime = new DateTime(), Response = value }
            };
        }
    }
}
