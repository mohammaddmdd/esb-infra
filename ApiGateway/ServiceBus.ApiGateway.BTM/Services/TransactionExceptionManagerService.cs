using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.GeneralModels.DI;
using Microsoft.Extensions.Options;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using Spring.Messaging.Nms.Core;

namespace ServiceBus.ApiGateway.BTM.Services
{
    public class TransactionExceptionManagerService : BackgroundService
    {
        private readonly ILogger<TransactionExceptionManagerService> _logger;
        private readonly IActiveMqListenToQueue _listenToQueue;
        private readonly Configs.Options _options;
        private readonly IMessageListener _messageListener;

        public TransactionExceptionManagerService(ILogger<TransactionExceptionManagerService> logger, IActiveMqListenToQueue listenToQueue, IOptions<Configs.Options> options, IActiveMqListenerServiceResolver serviceResolver)
        {
            _logger = logger;
            _listenToQueue = listenToQueue;
            _options = options.Value;
            _messageListener = serviceResolver.GetServiceByName("trxEx");
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (_options.QueueConfiguration.IsQueueEnable)
            {
                _logger.LogInformation("TrxExMgrSrv running at: {time}", DateTimeOffset.Now);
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
                Destination = _options.Job.TransactionExceptionInfo.ListenQueueName,
                ConcurrentConsumers = _options.Job.TransactionExceptionInfo.ConcurrentConsumers,
                MessageListener = _messageListener,
                AcknowledgementMode = _options.Job.TransactionExceptionInfo.AcknowledgementMode,
                ConnectionUri = _options.QueueConfiguration.ConnectionUri,
                QueuePassWord = _options.QueueConfiguration.QueuePassWord,
                QueueUserName = _options.QueueConfiguration.QueueUserName
            };
        }
    }
}
