using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders
{
    public abstract class ListenerBuilder<T> : BackgroundService
    {
        #region properties & constructors
        private readonly ILogger<ListenerBuilder<T>> _logger;
        private readonly IActiveMqListenToQueue _listenToQueue;
        protected ListenerConfiguration ListenerConfiguration;
        private readonly IMessageListener<T> _messageListener;

        public ListenerBuilder(ILogger<ListenerBuilder<T>> logger, IActiveMqListenToQueue listenToQueue,
            IMessageListener<T> messageListener, ListenerConfiguration listenerConfiguration)
        {
            _logger = logger;
            _listenToQueue = listenToQueue;
            ListenerConfiguration = listenerConfiguration;
            _messageListener = messageListener;
        }

        #endregion

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (ListenerConfiguration.IsQueueEnable)
            {
                _logger.LogInformation($"{ListenerConfiguration.ServiceName} service running at: {DateTimeOffset.Now}");
                try
                {
                    await _listenToQueue.CreateListener(CreateActiveMqListener());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                }
            }
            else
                _logger.LogInformation("AMQ is Disable Check AppSetting");
        }

        private IActiveMqListener CreateActiveMqListener()
        {
            return new ActiveMqListener
            {
                Destination = ListenerConfiguration.Destination,
                ConcurrentConsumers = ListenerConfiguration.ConcurrentConsumers,
                AcknowledgementMode = ListenerConfiguration.AcknowledgementMode,

                MessageListener = _messageListener,
                ConnectionUri = ListenerConfiguration.ConnectionUri,
                QueuePassWord = ListenerConfiguration.QueuePassWord,
                QueueUserName = ListenerConfiguration.QueueUserName
            };
        }

    }
}

