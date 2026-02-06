using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.SsoToken.TaxPayer.Order.Models;

//EX-2390
namespace Mediator.Ex.SsoToken.TaxPayer.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var apiOption = dispatcherMessage.ApiOptions;
                var ClientId = apiOption["Ex-GetToken-ClientId"]; 
                var ClientSecret = apiOption["Ex-GetToken-ClientSecret"];
                var Scope = apiOption["Ex-GetToken-Scope"];
                var GrantType = apiOption["Ex-GetToken-Granttype"];

                var outputRequest = OutputRequest.Create(ClientId, ClientSecret, GrantType, Scope);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.OAUTH.GETTOKEN", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 1000);
            }
        }
    }
}