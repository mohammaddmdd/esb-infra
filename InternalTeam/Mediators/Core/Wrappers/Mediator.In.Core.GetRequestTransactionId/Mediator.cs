using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.In.Core.GetRequestTransactionId.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.GetRequestTransactionId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (!string.IsNullOrEmpty(requestModel.TransactionKind))
                {
                    var transactionKind = Enum.Parse<TransactionKind>(requestModel.TransactionKind);
                    var transaction = await requestManager.GetRequestTransactionId(dispatcherMessage, requestModel.TransactionId, transactionKind);
                    if (transaction.IsSuccess)
                    {
                        dispatcherMessage.SetExtraValue("TransactionId", transaction.RequestTransactionId);
                    }
                    else
                    {
                        throw new MediatorException("Error in get request transaction id", transaction.RsCode);
                    }
                }
                else
                {
                    dispatcherMessage.SetExtraValue("TransactionId", requestModel.TransactionId);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}
