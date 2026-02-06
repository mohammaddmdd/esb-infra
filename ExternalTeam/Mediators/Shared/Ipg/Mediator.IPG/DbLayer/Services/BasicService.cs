using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Threading;

namespace Mediator.IPG.DbLayer.Services
{
    public abstract class BasicService
    {
        protected readonly ILogger logger;
        protected readonly DispatcherMessage dispatcherMessage;
        protected readonly IRequestManager requestManager;
        protected readonly IBackendCacheService cacheService;
        protected readonly DbManagement dbManagement;
        protected readonly SemaphoreSlim dbLock;

        public BasicService(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            requestManager = _requestManager;
            cacheService = _cacheService;
            dbManagement = DbManagement.Create(_dispatcherMessage, _logger, _requestManager, _cacheService);
            dbLock = new SemaphoreSlim(1, 1);
        }
    }
}
