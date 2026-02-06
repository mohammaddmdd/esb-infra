using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.GetTransactionId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isGenerateFourPartTrxId = false;
                var content = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrEmpty(content) && content != "#")
                    isGenerateFourPartTrxId = content.JsonDeserialize<RequestModel>().GenerateFourPartTrxId;

                var transactionId =
                    await requestManager.GenerateNewTid(dispatcherMessage.Client, isGenerateFourPartTrxId);
                await cacheService.SetTransactionId(dispatcherMessage.ClientId + ":" + transactionId);
                dispatcherMessage.EndPointResponse = new
                {
                    RsCode = 1,
                    Message = "عمليات با موفقيت انجام شد",
                    IsSuccess = true,
                    TransactionId = transactionId,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
    }
}