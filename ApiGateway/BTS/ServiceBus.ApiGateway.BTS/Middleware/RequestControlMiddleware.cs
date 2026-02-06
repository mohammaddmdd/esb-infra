using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTS.Middleware;

public class RequestControlMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestControlMiddleware> logger;
    private readonly NodeControlManager nodeControlManager;
    private readonly IInitiateActiveMq initiateActiveMq;
    ConcurrentStack<bool> nodeRequestCounter = new ConcurrentStack<bool>();
    public RequestControlMiddleware(RequestDelegate next, ILogger<RequestControlMiddleware> logger, NodeControlManager nodeControlManager)
    {
        _next = next;
        this.logger = logger;
        this.nodeControlManager = nodeControlManager;
        nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Http, "Http");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (nodeControlManager.IsProcessingLocked())
        {
            logger.LogInformation("BTS icomming http Locked");
            context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
            await context.Response.WriteAsync("BTS under construction");
        }
        else
        {
            nodeControlManager.IncreaseRequestCount(nodeRequestCounter, "Http");
            await _next(context);
            nodeControlManager.DecreaseRequestCount(nodeRequestCounter, "Http");
        }
    }
}


public static class RequestControlMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestControl(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestControlMiddleware>();
    }
}