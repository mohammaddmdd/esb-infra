using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.RequestHandler
{
    public interface IRequestCacheHandler
    {
        Task<bool> GetCacheRequest(RequestResponseModel requestResponse, RequestCacheKeys keys);
        Task SetCacheResponse(RequestResponseModel requestResponse, RequestCacheKeys cacheKeys);
        Task<RequestCacheKeys> CalculateCacheKey(RequestResponseModel requestResponse);
        Task CacheRequestNotFound(RequestResponseModel requestResponse);
    }
}
