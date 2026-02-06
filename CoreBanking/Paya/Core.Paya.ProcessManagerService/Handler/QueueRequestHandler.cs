
using Microsoft.Extensions.Options;
using ServiceBus.QueueProvider.Models;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.QueueProvider.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Options;
using Core.Paya.Shared.ConfigModels;

namespace Core.Paya.ProcessManagerService.Handler
{
    public interface IQueueRequestHandler
    {
        //Task<ResponseMessage> ProcessQueueRequest(ExternalQueueRequest model);
        Task<bool> SendToQueueAsync(QueueMessage queueMsg);
    }

    public class QueueRequestHandler : IQueueRequestHandler
    {
        private readonly ILogger<QueueRequestHandler> _logger;
        private readonly IActiveMqDynamicHandler _dynamicHandler;
        private readonly IOptions<ESBConfig> _queueOption;
        private IMemoryCache _memCache;

        public QueueRequestHandler(ILogger<QueueRequestHandler> logger,
            IActiveMqDynamicHandler dynamicHandler,
            IOptions<ESBConfig> queueOption,
            IMemoryCache memCache)
        {
            _logger = logger;
            _dynamicHandler = dynamicHandler;
            _queueOption = queueOption;
            _memCache = memCache;
        }
        public async Task<bool> SendToQueueAsync(QueueMessage queueMsg)
        {
            try
            {
                var queueResult = await _dynamicHandler.SendAsync(queueMsg);

                _logger.ManageQueueInfo("SendingToQUeueAsync");
                return queueResult;
            }
            catch (Exception ex)
            {
                _logger.ManageQueueFinalException("ErrorSendingToQUeueAsync", ex);
                return false;
            }
        }
    }
}
