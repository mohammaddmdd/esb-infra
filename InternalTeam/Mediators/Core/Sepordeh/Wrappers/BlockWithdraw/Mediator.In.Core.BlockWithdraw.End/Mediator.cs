using Mediator.In.Core.BlockWithdraw.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.BlockWithdraw.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var blockDepositExtraValue = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.BLOCKDEPOSITWITHOUTAMOUNTPHOENIX".ToUpper());
                var newBlockDepositResponseModel = blockDepositExtraValue.JsonDeserialize<BlockDepositWithoutAmountPhoenixResponseModel>();

                if (newBlockDepositResponseModel != null)
                {
                    var blockOrUnBlockLetterId = newBlockDepositResponseModel.ResultData?.TraceNumber;
                    var transactionDate = newBlockDepositResponseModel.ResultData?.TransactionDate;
                    var message = newBlockDepositResponseModel.Message;
                    var rsCode = newBlockDepositResponseModel.RsCode;

                    dispatcherMessage.EndPointResponse = ResultModel.SetSuccessModel(message, rsCode, blockOrUnBlockLetterId, transactionDate);
                }
                dispatcherMessage.FlowState = false;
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