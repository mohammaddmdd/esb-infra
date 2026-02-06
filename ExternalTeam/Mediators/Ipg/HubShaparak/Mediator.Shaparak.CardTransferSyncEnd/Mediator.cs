using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.CardTransferSyncEnd.Models;
using Mediator.Shaparak.CardTransferSyncEnd.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Shaparak.CardTransferSyncEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>(MediatorConst.TransactionResponse);
                Result result;
                Message message;
                if (!string.IsNullOrWhiteSpace(body))
                {

                    var inputRequest = body.JsonDeserialize<InputRequest>();
                    if (inputRequest.IsSuccess)
                    {
                        inputRequest.Amount = dispatcherMessage.GetExtraValue<long>(MediatorConst.IssuerAmount);
                        inputRequest.TrackingNumber = dispatcherMessage.GetExtraValue<string>(MediatorConst.IssuerTransactionId);
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var requestDateTime = dispatcherMessage.RequestResponse.RequestDateTime;
                        result = Result.Create(message, requestDateTime, inputRequest);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(inputRequest.RsCode);
                        result = Result.Create(message, null);
                    }

                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    result = Result.Create(message, null);
                }
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
