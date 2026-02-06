using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.ActiveMQ.Commands;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider
{
    public class ActiveMqListenToQueue : IActiveMqListenToQueue
    {
        private readonly ILogger _logger;
        private readonly QueueConfiguration _option;

        public ActiveMqListenToQueue(ILogger<ActiveMqListenToQueue> logger, QueueConfiguration option)
        {
            _logger = logger;
            _option = option;
        }

        public Task<ContainerMessageListener> CreateListener(IActiveMqListener listener)
        {
            if (!_option.IsQueueEnable)
            {
                _logger.LogInformation("ActiveMQ is Diable Check AppSetting");
                return null;
            }

            try
            {
                var messageListener = new ContainerMessageListener(_logger)
                {
                    Destination = new ActiveMQQueue(listener.Destination),
                    ConcurrentConsumers = listener.ConcurrentConsumers,
                    options = _option,
                    MessageListener = listener.MessageListener,
                    ConnectionFactory = new ConnectionFactory(listener.ConnectionUri)
                    {
                        CopyMessageOnSend = false,
                        AsyncSend = true,
                        UserName = listener.QueueUserName,
                        Password = listener.QueuePassWord
                    },
                    SessionAcknowledgeMode = (AcknowledgementMode)listener.AcknowledgementMode
                };

                messageListener.AfterPropertiesSet();

                return Task.FromResult(messageListener);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,$"CreateListener Error - {ex.Message}");
                throw;
            }
        }
    }
}
