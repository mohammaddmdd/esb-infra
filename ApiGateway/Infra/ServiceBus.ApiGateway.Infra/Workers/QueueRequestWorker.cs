using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using Spring.Messaging.Nms.Core;
using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Workers
{
    public class QueueRequestWorker : IQueueRequestWorker
    {
        private readonly ILogger<QueueRequestWorker> _logger;
        private readonly QueueConfiguration _option;
        private readonly IActiveMqListenToQueue _listenToQueue;
        private readonly IMessageListener _messageListener;

        public QueueRequestWorker(ILogger<QueueRequestWorker> logger, QueueConfiguration option,
            IActiveMqListenToQueue listenToQueue,
            IMessageListener messageListener)
        {
            _logger = logger;
            _option = option;
            _listenToQueue = listenToQueue;
            _messageListener = messageListener;
        }

        public async Task ExecuteAsync()
        {
            _logger.LogDebug("Start Worker ESB Multichannel Queue Listener");
            try
            {
                var result = await _listenToQueue.CreateListener(CreateActiveMqListener());
                result.InitializeListener();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ESB Multichannel Error {ex.Message}");
            }
        }

        private IActiveMqListener CreateActiveMqListener()
        {
            var queueName = "testReadQ";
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
