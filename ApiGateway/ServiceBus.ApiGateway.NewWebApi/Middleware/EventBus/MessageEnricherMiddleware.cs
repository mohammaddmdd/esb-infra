using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware.EventBus
{
    public class MessageEnricherMiddleware
    {

        private readonly EsbRequestDelegate _next;
        private readonly ILogger<MessageEnricherMiddleware> _logger;
        private IHeadersHandler _headersHandler;
        private IApiCircuitBreakerProtectorFactory _apiCircuitBreakerProtectorFactory;

        public MessageEnricherMiddleware(EsbRequestDelegate next, ILogger<MessageEnricherMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(RequestContext context, IHeadersHandler headersHandler, IRequestManager requestManager, EventBusOptions eventBusOptions, IApiCircuitBreakerProtectorFactory apiCircuitBreakerProtectorFactory)
        {
            _headersHandler = headersHandler;
            _apiCircuitBreakerProtectorFactory = apiCircuitBreakerProtectorFactory;

            var requestResponse = context.GetRequestResponse();
            var module = await requestManager.CheckRouting(requestResponse, context);
            requestResponse.Module = module;

            string kafkaClient = eventBusOptions.EventBusApiKey;
            var client = await requestManager.GetClientByApiKeyAsync(kafkaClient);
            requestResponse.Client = client;
            var claims = new List<Claim>
            {
                new Claim(Constants.Claims.ApiKey, kafkaClient),
                new Claim(Constants.Claims.CustomerId, client.CustomerId.ToString(), ClaimValueTypes.Integer32),
                new Claim(Constants.Claims.ClientId, client.Id.ToString(), ClaimValueTypes.Integer32)
            };
            var principal = new ClaimPrincipal(new ClaimIdentity(claims));
            var ticket = new AuthenticationTicket(principal, Constants.Authentication.NoAuth);
            var authResult = AuthenticateResult.Success(ticket, client);
            context.User.AddIdentities(authResult.Principal.Identities);

            var clientAccess = await requestManager.GetClientServiceAccess(requestResponse);
            requestResponse.Subscription = clientAccess;
            requestResponse.SubscriptionApi = clientAccess.RequestSubscriptionApi;

            requestResponse.RequestHeaders = CalculateRequestHeaders(context, requestResponse);
            await _apiCircuitBreakerProtectorFactory.CreateApiCircuitBreakerProtector().Protect(module);
            context.RequestResponse = requestResponse;
            await _next(context);
        }

        private Dictionary<string, string[]> CalculateRequestHeaders(RequestContext request, RequestResponseModel requestResponse)
        {
            var requestHeaders = _headersHandler.ComputeRequestHeaders(requestResponse, request);

            var currentSoapAction = requestHeaders.ContainsKey(Constants.Header.SoapAction) && !string.IsNullOrWhiteSpace(requestHeaders[Constants.Header.SoapAction].ToString())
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
