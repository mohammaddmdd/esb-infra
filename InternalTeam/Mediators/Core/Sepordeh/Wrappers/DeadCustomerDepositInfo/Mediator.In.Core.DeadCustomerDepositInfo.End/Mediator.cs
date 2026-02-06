using Mediator.In.Core.DeadCustomerDepositInfo.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.DeadCustomerDepositInfo.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var deadCustomerDepositInfoExtraValue = dispatcherMessage.GetExtraValue<string>("Response-Mediator.In.Core.DeadCustomerDepositInfo".ToUpper());
                var deadCustomerDepositInfoResponseModel = deadCustomerDepositInfoExtraValue.JsonDeserialize<DeadCustomerDepositInfoResponseModel>();
                var batchInquiryCardTransactionResponseModel = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}").JsonDeserialize<BatchInquiryCardTransactionResponseModel>();
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, deadCustomerDepositInfoResponseModel, batchInquiryCardTransactionResponseModel);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}
