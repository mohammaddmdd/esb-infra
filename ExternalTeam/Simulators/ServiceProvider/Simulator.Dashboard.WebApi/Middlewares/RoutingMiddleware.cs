using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Delegates;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models.ContextModels;

namespace Simulator.Dashboard.WebApi.Middlewares
{
    public class RoutingMiddleware
    {
        private readonly SimulatorRequestDelegate _next;
        private IResponseHelper _responseHelper;
        private IRequestManager _requestManager;
        private readonly ILogger _logger;

        public RoutingMiddleware(SimulatorRequestDelegate next, ILogger<RoutingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(RequestContext httpContext, IRequestManager requestManager, IResponseHelper responseHelper)
        {
            _requestManager = requestManager;
            _responseHelper = responseHelper;

            try
            {
                await _requestManager.CheckRouting(httpContext);
            }
            catch (Exception ex)
            {
                _logger.SimulatorCatch($"RoutingMiddleware catch: {ex.Message}", ex);
                _responseHelper.SetFailedResponse(httpContext, HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}