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
using Mediator.Ex.In.GetCardInformation.Result.Models;

namespace Mediator.Ex.In.GetCardInformation.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cardAuth = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT");
                var cardInfo = dispatcherMessage.GetExtraValue<string>("CardInformation");

                if (string.IsNullOrWhiteSpace(cardAuth) || string.IsNullOrWhiteSpace(cardInfo))
                    throw new MediatorException("CardAuth/CardInfoResponseIsNull", 0);

                var cardInfoResponse = cardInfo.JsonDeserialize<CardInfoResponse>();
                var cardAuthResponse = cardAuth.JsonDeserialize<CardAuthenticateResponse>();

                if (cardInfoResponse.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = SuccessResult.Set(message, cardAuthResponse, cardInfoResponse).ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = FailedResult.Set(cardInfoResponse).ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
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
