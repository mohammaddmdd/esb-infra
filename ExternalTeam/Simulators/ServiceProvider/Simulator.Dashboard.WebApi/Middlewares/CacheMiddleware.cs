using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Helpers;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models;
using Simulator.Shared.Enums;
using Simulator.Shared.Delegates;
using Simulator.Shared.Models.ContextModels;

namespace Simulator.Dashboard.WebApi.Middlewares
{
    public class CacheMiddleware
    {
        private readonly SimulatorRequestDelegate _next;
        private IMemoryCacheManager _memoryCacheManager;
        private IRequestManager _requestManager;

        public CacheMiddleware(SimulatorRequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(RequestContext httpContext, IMemoryCacheManager memoryCacheHelper, IRequestManager requestManager)
        {
            _memoryCacheManager = memoryCacheHelper;
            _requestManager = requestManager;

            var reqSpec = await _requestManager.ExtractRequestSpec(httpContext);
            var cachedReq = await _memoryCacheManager.GetSimulatedRequest(reqSpec);
            if (cachedReq != null)
                await _requestManager.CalculateConditions(cachedReq, httpContext, reqSpec);
            else
                await _next(httpContext);
        }
    }
}