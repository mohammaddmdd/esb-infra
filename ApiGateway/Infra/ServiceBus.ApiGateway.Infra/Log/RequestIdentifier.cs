using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public static class RequestIdentifier
    {
        public const string HeaderKey = "RequestGUID";

        public static string GenerateID()
        {
            return Guid.NewGuid().ToString("N");
        }

        public static string GetRequestId
        {
            get
            {
                var httpContext = new HttpContextAccessor(); 
                List<string> headerValues = httpContext.HttpContext.Request?.Headers.GetValue(HeaderKey).ToList();
                var requestId = headerValues?[0];

                return string.IsNullOrEmpty(requestId) ? string.Empty : requestId;
            }
        }
    }
}
