using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Dgt.Pod.SSO.ShareKeyId.Result.Shares;
using Mediator.Ex.Dgt.Pod.SSO.ShareKeyId.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Dgt.Pod.SSO.ShareKeyId.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var shareKeyIdResponse = dispatcherMessage.GetExtraValue<string>($"{ShareKeyIdResultConst.Response}-{ShareKeyIdResultConst.ShareKeyIdMediatorName.ToUpper()}");
                if (string.IsNullOrEmpty(shareKeyIdResponse))
                    throw new MediatorException("shareKeyId response is null", 0);
                var shareKeyIdResult = shareKeyIdResponse.JsonDeserialize<ShareKeyIdResult>();
                if (shareKeyIdResult.IsSuccess)
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = shareKeyIdResponse;
                    dispatcherMessage.ContentType = ShareKeyIdResultConst.JsonContentType;
                    dispatcherMessage.FlowState = false;
                }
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
