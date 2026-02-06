using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models;

namespace Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH");

                if (string.IsNullOrWhiteSpace(response))
                    throw new MediatorException("CardAuthResponseIsNull", 0);

                var cardAuthResponse = response.JsonDeserialize<CardAuthenticateResponse>();

                if (cardAuthResponse.IsSuccess)
                {
                    var outputRequest = AuthenticateResult.Set(cardAuthResponse);
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", outputRequest.ToJson());
                    var cardNumber = dispatcherMessage.GetExtraValue<string>("CARDNUMBER-MEDIATOR.IPG.CARDAUTHENTICATEFROMSWITCH");
                    dispatcherMessage.SetExtraValue("CardHolderAuthReq", OutputRequest.Set(cardNumber).ToJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = Models.Result.Set(cardAuthResponse).ToJson();
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.IsPreMediationStep = false;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
