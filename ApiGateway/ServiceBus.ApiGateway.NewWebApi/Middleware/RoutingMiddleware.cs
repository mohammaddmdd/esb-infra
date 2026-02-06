using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using ServiceBus.ApiGateway.NewWebApi.Helper;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class RoutingMiddleware : IDisposable
    {
        private readonly EsbRequestDelegate _next;
        private readonly IApiCircuitBreakerProtectorFactory _apiCircuitBreakerProtectorFactory;
        private readonly Dictionary<string, DateTime> _circuitOpenIntervalLastUpdateTime = new Dictionary<string, DateTime>();
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private IHeadersHandler _headersHandler;
        public RoutingMiddleware(EsbRequestDelegate next, IApiCircuitBreakerProtectorFactory apiCircuitBreakerProtectorFactory)
        {
            _next = next;
            _apiCircuitBreakerProtectorFactory = apiCircuitBreakerProtectorFactory;
        }

        //just for test
        public async Task InvokeAsync(RequestContext context, IRequestManager requestManager,IHeadersHandler headersHandler)
        {
            _headersHandler = headersHandler;
            var requestResponse = context.GetRequestResponse();

			using var _ = ObservabilityHelper.AddToTrace("RoutingMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			if (requestResponse.HttpRequestCallType != HttpRequestCallType.AsyncCall)
            {
                var module = await requestManager.CheckRouting(requestResponse, context);

                await _apiCircuitBreakerProtectorFactory.CreateApiCircuitBreakerProtector().Protect(module, _circuitOpenIntervalLastUpdateTime, RunningSemaphore);

                requestResponse.RequestUrl += $"{(!string.IsNullOrEmpty(module.RequestModuleApi.RequestSoapAction) ? $";SoapAction:{module.RequestModuleApi.RequestSoapAction}" : "")}";
                requestResponse.Module = module;
                //context.SetRequestResponse(requestResponse);
            }
            if(requestResponse.HttpRequestCallType == HttpRequestCallType.SelfCall)
                requestResponse.RequestHeaders = CalculateRequestHeaders(context, requestResponse);

            await _next(context); 
        }
        private Dictionary<string, string[]> CalculateRequestHeaders(RequestContext request, RequestResponseModel requestResponse)
        {
            var requestHeaders = _headersHandler.ComputeRequestHeaders(requestResponse, request);

            var currentSoapAction = requestHeaders.ContainsKey(Constants.Header.SoapAction) && !string.IsNullOrWhiteSpace(requestHeaders[Constants.Header.SoapAction].ToSafeString())
                ? requestHeaders[Constants.Header.SoapAction]
                : null;

            if (requestResponse.Module.ModuleType == ModuleType.Soap && currentSoapAction == null)
            {
                if (string.IsNullOrEmpty(requestResponse.Module.RequestModuleApi.SoapAction))
                    throw ServiceBusServerException.SoapActionIsEmpty(requestResponse.SubscriptionApi.EndPoints.FirstOrDefault()?.MethodName);

                if (requestHeaders.ContainsKey(Constants.Header.SoapAction))
                    requestHeaders[Constants.Header.SoapAction] = new[] { requestResponse.Module.RequestModuleApi.SoapAction };
                else
                    requestHeaders.Add(Constants.Header.SoapAction, new[] { requestResponse.Module.RequestModuleApi.SoapAction });
            }

            return requestHeaders;
        }
        public void Dispose()
        {
            _circuitOpenIntervalLastUpdateTime.Clear();
            RunningSemaphore.Release();
            RunningSemaphore.Dispose();
        }
    }
}
