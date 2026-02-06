using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.Observability;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class CacheMiddleware
    {
        private readonly EsbRequestDelegate _next;
        private readonly ILogger _logger;
        public CacheMiddleware(EsbRequestDelegate next, ILogger<CacheMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(RequestContext httpContext, IRequestCacheHandler requestCacheHandler)
        {
			using var _ = ObservabilityHelper.AddToTrace("CacheMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			var requestResponse = httpContext.GetRequestResponse();

            if (SystemSettings.RequestManagerOptions.EsbEnableCaching && requestResponse.Module.RequestModuleApi.EnableCaching)
            {
                var cacheKeys = await requestCacheHandler.CalculateCacheKey(requestResponse);

                if (string.IsNullOrWhiteSpace(cacheKeys.EsbKeys?.Key) && string.IsNullOrWhiteSpace(cacheKeys.ClientKeys?.Key))
                {
					_logger.LogWarning("skip caching because of empty cache keys");
                    await _next(httpContext);
                    requestResponse.EsbResponseMessage.Headers?.TryAdd("FromCache", new string[] { "false" });
                }
                else if (cacheKeys.ClientKeys == null || cacheKeys.ClientKeys.UseCache == Core.Business.Enums.UseCache.WithOutCache)
                {
                    await _next(httpContext);
                    await requestCacheHandler.SetCacheResponse(requestResponse, cacheKeys);
                    requestResponse.EsbResponseMessage.Headers?.TryAdd("FromCache", new string[] { "false" });
                }
                else
                {
                    var res = await requestCacheHandler.GetCacheRequest(requestResponse, cacheKeys);
                    if (!res && cacheKeys.ClientKeys.UseCache == Core.Business.Enums.UseCache.OnlyCache)
                    {
                        await requestCacheHandler.CacheRequestNotFound(requestResponse);
                    }
                    else if (!res)
                    {
                        await _next(httpContext);
                        await requestCacheHandler.SetCacheResponse(requestResponse, cacheKeys);
                        requestResponse.EsbResponseMessage.Headers?.TryAdd("FromCache", new string[] { "false" });
                    }
                    else
                        requestResponse.EsbResponseMessage.Headers?.TryAdd("FromCache", new string[] { "true" });
                }
            }
            else
                await _next(httpContext);

           // httpContext.SetRequestResponse(requestResponse);
        }
    }
}
