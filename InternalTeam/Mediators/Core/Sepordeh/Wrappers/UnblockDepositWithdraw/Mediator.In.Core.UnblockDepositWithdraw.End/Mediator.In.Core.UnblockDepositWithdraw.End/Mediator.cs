using Mediator.In.Core.UnblockDepositWithdraw.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnblockDepositWithdraw.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var blockDepositExtraValue = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.UNBLOCKDEPOSITWITHOUTAMOUNTPHOENIX".ToUpper());
                var responseDateTime = dispatcherMessage.GetExtraValue<string>("RESPONSEDATETIME-MEDIATOR.IN.CORE.UNBLOCKDEPOSITWITHOUTAMOUNTPHOENIX".ToUpper());
                var newBlockDepositResponseModel = blockDepositExtraValue.JsonDeserialize<UnblockDepositWithoutAmountPhoenixResponseModel>();
                
                dispatcherMessage.EndPointResponse = ResultModel.SetSuccessModel(newBlockDepositResponseModel, responseDateTime);
                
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