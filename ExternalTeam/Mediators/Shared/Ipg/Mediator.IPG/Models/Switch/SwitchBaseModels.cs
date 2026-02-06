using Mediator.IPG.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.Models.Switch
{
    public abstract class SwitchBase
    {
        protected readonly ILogger logger;
        protected readonly DispatcherMessage dispatcherMessage;
        protected readonly IRequestManager requestManager;
        protected readonly IBackendCacheService cacheService;
        protected readonly UtilityManagments utilityManagments;
        const string DefaultDateTimeFormat = "yyyy/MM/dd HH:mm:ss";

        public SwitchBase(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            requestManager = _requestManager;
            cacheService = _cacheService;
            utilityManagments = new UtilityManagments(_dispatcherMessage, _logger, _requestManager, _cacheService);
        }
    }
}
