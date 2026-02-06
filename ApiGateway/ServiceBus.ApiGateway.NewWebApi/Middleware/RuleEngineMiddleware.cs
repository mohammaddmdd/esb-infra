using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using System.Diagnostics;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class RuleEngineMiddleware
    {
        private readonly EsbRequestDelegate _next;
        private readonly ILogger _logger;
        private IBusinessRuleEngineHandler _businessRuleEngine;


        public RuleEngineMiddleware(EsbRequestDelegate next, ILogger<RuleEngineMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(RequestContext httpContext, IBusinessRuleEngineHandler businessRuleEngine)
        {
			using var _ = ObservabilityHelper.AddToTrace("RuleEngineMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			_businessRuleEngine = businessRuleEngine;
            var requestResponse = httpContext.GetRequestResponse();

            var ruleEngineReqResult = await _businessRuleEngine.InputProcessAsync(requestResponse, httpContext);

            if (ruleEngineReqResult.IsSuccess)
            {
                requestResponse.OutComingHttpResponseBody = string.Empty;
                //await _next.Invoke(httpContext);

                await _next(httpContext);

                if (!string.IsNullOrEmpty(requestResponse.ResponseBody) && httpContext.Response.StatusCode >= 200 && httpContext.Response.StatusCode <= 299)
                {
                    var ruleEngineResFilterResult = await _businessRuleEngine.OutPutFilterProcessAsync(requestResponse, httpContext);
                    if (!ruleEngineResFilterResult.IsSuccess)
                    {
                        requestResponse.EsbResponseMessage = ruleEngineResFilterResult.Response;
                        return;
                    }

                    if (ruleEngineResFilterResult.Response != null)
                        requestResponse.EsbResponseMessage = ruleEngineResFilterResult.Response;

                    var ruleEngineResResult = await _businessRuleEngine.OutputProcessAsync(requestResponse, httpContext);

                    if (ruleEngineResResult.Response != null)
                        requestResponse.EsbResponseMessage = ruleEngineResResult.Response;


                    SetOriginalRequestBody(requestResponse);
                }
            }
            else
            {
                SetOriginalRequestBody(requestResponse);
                requestResponse.EsbResponseMessage = ruleEngineReqResult.FailedResponse;
            }

            //httpContext.SetRequestResponse(requestResponse);
        }

        private void SetOriginalRequestBody(RequestResponseModel requestResponse)
        {
            requestResponse.IncomingHttpRequestBody = requestResponse.RequestBodyBytes.ConvertToString()
            .ReadyToLog(requestResponse.Module.RequestModuleApi.ModuleApiRegexes?.Where(w => w.LogPort == ModuleApiLogPort.IncomingHttpRequestBody).ToList(), requestResponse.ContentType);
        }
    }
}