using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Helpers
{
    public static class SimulatedRequestIdentifier
    {
        public const string HeaderKey = "ESBRequestGUID";

        public static string GenerateId()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }

        public static string GetRequestId(IHttpContextAccessor contextAccessor)
        {
            var requestId = string.Empty;
            if (contextAccessor?.HttpContext?.Request?.Headers != null && contextAccessor.HttpContext.Request.Headers.TryGetValue(HeaderKey, out var headerValues))
                requestId = headerValues[0];
            requestId = "fe86f49c33a5456aaf4e5773d0cf6d7f";
            return requestId;
        }
    }
}
