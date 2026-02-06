using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.CardHolderInquirySyncEnd.Shared;
using Mediator.Shaparak.CardHolderInquirySyncEnd.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Shaparak.CardHolderInquirySyncEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var content = dispatcherMessage.GetExtraValue<string>(HubConst.CardInformationResponse);
                if (string.IsNullOrEmpty(content))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    var result = Result.CreateFailed(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    var inputRequest = content.JsonDeserialize<InputRequest>();
                    if (inputRequest.IsSuccess)
                    {
                        inputRequest.Amount = dispatcherMessage.GetExtraValue<long>(HubConst.IssuerAmount);
                        inputRequest.TrackingNumber = dispatcherMessage.GetExtraValue<string>(HubConst.IssuerTransactionId);

                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var result = Result.CreateSuccess(message, inputRequest, dispatcherMessage.RequestResponse.RequestDateTime);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(inputRequest.RsCode);
                        var result = Result.CreateFailed(message);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                }

                dispatcherMessage.ContentType = HubConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
