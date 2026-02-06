using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.NewWebApi.Helper;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class AuthorizeMiddleware
    {
        private readonly ILogger _logger;
        private IAuthorizeHandler _authorizeHandler;
        private IHeadersHandler _headersHandler;
        private IRequestResponseSettingHandler _requestResponseSettingHandler;
        private readonly EsbRequestDelegate _next;


        public AuthorizeMiddleware(EsbRequestDelegate next, ILogger<AuthorizeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(RequestContext requestContext, IAuthorizeHandler authorizeHandler,IHeadersHandler headersHandler, IRequestResponseSettingHandler requestResponseSettingHandler)
        {
			using var _ = ObservabilityHelper.AddToTrace("AuthorizeMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			_authorizeHandler = authorizeHandler;
            _headersHandler = headersHandler;
            _requestResponseSettingHandler = requestResponseSettingHandler;
            var requestResponse = (RequestResponseModel)requestContext.RequestResponse;

            if (requestResponse.HttpRequestCallType != HttpRequestCallType.AsyncCall)
            {
                requestResponse = await PolicyEvaluatorAsync(requestContext, requestResponse);

                requestResponse.RequestHeaders = CalculateRequestHeaders(requestContext, requestResponse);

                if (requestResponse.SubscriptionApi.IsRequestEncryptionMandatory && !requestContext.Request.BigRequest)
                {
                    var decryptRequest = await _requestResponseSettingHandler.DecryptRequestAsync(
                        requestContext.Request.Headers, requestResponse.RequestBodyBytes,
                        SystemSettings.PrivateKey , 
                        requestResponse?.Module?.RequestModuleApi?.LogState);

                    requestContext.Request.Body = decryptRequest;
                    requestResponse.RequestBodyBytes = decryptRequest;
                }

               // requestContext.SetRequestResponse(requestResponse);
            }
            else
            {
				_logger.LogWithState("Authorize SelfCall", requestResponse?.Module?.RequestModuleApi?.LogState);
            }

            await _next(requestContext);
        }

		private async Task<RequestResponseModel> PolicyEvaluatorAsync(RequestContext context, RequestResponseModel requestResponse)
        {
            var tokenPayload = !string.IsNullOrEmpty(context.Request.Headers.GetValue("OAuth-2").FirstOrDefault()) ? (Dictionary<string, object>)context.Items.GetValue("TokenPayload") : new Dictionary<string, object>() { };
            requestResponse.TokenPayload = tokenPayload;

            var scopeList = tokenPayload.TryGetValue("scope", out object scopes) ? scopes.ToSafeString().SplitString(" ").ToList() : null;

            requestResponse.Subscription = await _authorizeHandler.EvaluationAsync(requestResponse, scopeList);
            requestResponse.SubscriptionApi = requestResponse.Subscription.RequestSubscriptionApi;

            await _authorizeHandler.EvaluationByAuthSchemaAsync(requestResponse);

            return requestResponse;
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
    }
}
