using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using Spring.Messaging.Nms.Core;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.HostedServices
{
    public class EsbAsyncRequestService : BackgroundService
    {
        private readonly ILogger<EsbAsyncRequestService> _logger;
        private readonly IActiveMqListenToQueue _listenToQueue;
        private readonly QueueConfiguration _option;
        private readonly IMessageListener _messageListener;
        public EsbAsyncRequestService(ILogger<EsbAsyncRequestService> logger, QueueConfiguration option, IActiveMqListenToQueue listenToQueue, IMessageListener messageListener)
        {
            _logger = logger;
            _option = option;
            _listenToQueue = listenToQueue;
            _messageListener =messageListener;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogDebug("Start Worker EsbAsyncRequest Queue Listener");
            try
            {
                await _listenToQueue.CreateListener(CreateActiveMqListener());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"EsbAsyncRequestWorker Error {ex.Message}");
            }
        }

        private IActiveMqListener CreateActiveMqListener()
        {
            var queueName = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
            queueName = queueName.Insert(queueName.IndexOf('?'), $"/{Environment.MachineName}");
            return new ActiveMqListener
            {
                Destination = queueName,
                ConcurrentConsumers = SystemSettings.RequestManagerOptions.AsyncRequestConcurrentConsumers,
                MessageListener = _messageListener,
                AcknowledgementMode = SystemSettings.RequestManagerOptions.AsyncRequestAcknowledgementMode,
                ConnectionUri = _option.ConnectionUri,
                QueuePassWord = _option.QueuePassWord,
                QueueUserName = _option.QueueUserName
            };
        }

    }
}
