using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.BTM.GetAhkamBlockDepositTransaction
{
    internal class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var depositRequest = dispatcherMessage.GetExtraValue<string>("UnBlockDepositRequest");

            if (string.IsNullOrEmpty(depositRequest))
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new
                {
                    ErrorCode = message.RsCode,
                    ErrorMessage = message.FaMessage
                }.ToJson();
                dispatcherMessage.FlowState = false;
                return;
            }
            try
            {
                var blockRequest = depositRequest.JsonDeserialize<UnblockDepositModel>();
                dispatcherMessage.SecondaryBodyBytes = new
                {
                    LetterNumber = blockRequest.BlockLetterNumber,
                    blockRequest.AccountNumber,
                    blockRequest.PersonCode,
                    dispatcherMessage.RequestId
                }.ToJson().ConvertToBytes();
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowExc", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new
                {
                    ErrorCode = message.RsCode,
                    ErrorMessage = message.FaMessage
                }.ToJson();
                dispatcherMessage.FlowState = false;
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.SetExtraValue("AhkamTransaction", dispatcherMessage.EndPointResponse);
        }
    }
}
