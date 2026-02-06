using Mediator.Ex.Chakad.PersistElecChequeInternalCall.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Chakad.PersistElecChequeInternalCall
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.IN.CORE.PERSISTELECCHEQUE");
            dispatcherMessage.SecondaryBodyBytes = body.ConvertToBytes();
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (!string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                dispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.IN.CORE.PERSISTELECCHEQUE", dispatcherMessage.EndPointResponse);
            
            else
            {
                Message message = await requestManager.GetResultMessageByRsCode(804);
                var result = Result.Create(message).ToSafeJson();
                dispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.IN.CORE.PERSISTELECCHEQUE", result);
            }
        }
    }
}
