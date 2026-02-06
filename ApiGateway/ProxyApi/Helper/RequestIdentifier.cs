using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ProxyApi.Helper
{
    public static class RequestIdentifier
    {
        public const string HeaderKey = "RequestGUID";

        internal static string GenerateId()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }

        public static string GetRequestId(IHttpContextAccessor contextAccessor)
        {
            var requestId = string.Empty;
            if (contextAccessor?.HttpContext?.Request?.Headers!=null && contextAccessor.HttpContext.Request.Headers.TryGetValue(HeaderKey, out var headerValues))
                requestId = headerValues[0];
            return requestId;
        }
    }
}
