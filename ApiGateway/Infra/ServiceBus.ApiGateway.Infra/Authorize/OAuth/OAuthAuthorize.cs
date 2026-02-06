using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;

namespace ServiceBus.ApiGateway.Infra.Authorize.OAuth
{
    public sealed class OAuthAuthorize : AuthorizationPolicy, IOAuthAuthorize
    {        
        public OAuthAuthorize(ILogger<OAuthAuthorize> logger, IRequestManager requestManager) : base(logger, requestManager)
        {
        }

        public async Task<SubscriptionModel> EvaluationAsync(RequestResponseModel requestResponseModel, List<string> oAuthScopes = null)
        {
            var subscription = await GetClientAccessByScopeAsync(requestResponseModel,oAuthScopes);
            if (subscription != null && subscription.IsActive && subscription.RequestSubscriptionApi.IsActive) 
                return subscription;

            try
            {
				subscription = await SetClientAccessByScopeAsync(requestResponseModel, oAuthScopes);
                if (subscription == null)
                    throw ServiceBusClientException.NoSubscription(requestResponseModel.Client.Id, requestResponseModel.RequestUri.AbsolutePath);
            }
            catch (ServiceBusClientException ex)
            {
                throw;
            }
            catch (Exception ex) 
            {
                Logger.LogError(ex, ex.Message);
                throw ServiceBusClientException.NoSubscription(requestResponseModel.Client.Id, requestResponseModel.RequestUri.AbsolutePath);
            }            
            return subscription;
        }

        public Task<SubscriptionModel> SetClientAccessByScopeAsync(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        {
            return RequestManager.SetClientServiceAccessByOauth(requestResponseModel, tokenScopes);
        }

        public Task<SubscriptionModel> GetClientAccessByScopeAsync(RequestResponseModel requestResponseModel, List<string> tokenScopes)
        {
            return RequestManager.GetClientServiceAccessOauth(requestResponseModel, tokenScopes);
        }

    }
}