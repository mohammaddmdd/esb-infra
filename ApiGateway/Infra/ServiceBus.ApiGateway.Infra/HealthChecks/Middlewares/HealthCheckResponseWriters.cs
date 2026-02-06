// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.HealthChecks.Middlewares
{
    public static class HealthCheckResponseWriters
    {
        public static async Task WriteMinimalPlaintext(HttpContext httpContext, HealthReport result)
        {
            httpContext.Response.ContentType = "text/plain";
            await httpContext.Response.WriteAsync(result.Status.ToString());
        }
    }
}