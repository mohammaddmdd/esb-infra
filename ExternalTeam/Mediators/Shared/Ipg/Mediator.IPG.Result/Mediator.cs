using Mediator.IPG.Result.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var ipgResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IPG");
                if (string.IsNullOrWhiteSpace(ipgResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", 0);

                var uri = dispatcherMessage.RequestResponse.RequestUri.AbsolutePath;
                if (uri.Contains("GetCardInformation", StringComparison.OrdinalIgnoreCase))
                {
                    var response = ipgResponse.JsonDeserialize<CardInfoResponse>() ?? throw new MediatorException("EndPointResponseIsNull", 0);
                    var result = CardInfoResult.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else if (uri.Contains("Transfer", StringComparison.OrdinalIgnoreCase))
                {
                    var response = ipgResponse.JsonDeserialize<TransferResponse>() ?? throw new MediatorException("EndPointResponseIsNull", 0);
                    var result = TransferResult.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else if (uri.Contains("GenerateOtpWithCardAuthenticate", StringComparison.OrdinalIgnoreCase))
                {
                    var response = ipgResponse.JsonDeserialize<CardAuthenticateResponse>() ?? throw new MediatorException("EndPointResponseIsNull", 0);                    
                    if (response.IsSuccess)
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else
                    {
                        var result = CardAuthenticateResult.Create(response);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                    throw new MediatorException("InvalidUri", 0);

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
