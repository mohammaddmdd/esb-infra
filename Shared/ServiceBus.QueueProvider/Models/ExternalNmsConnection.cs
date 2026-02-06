using System;
using System.Collections.Concurrent;
using System.Linq;
using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Interfaces;
using Spring.Messaging.Nms.Connections;

namespace ServiceBus.QueueProvider.Models
{

    public class ExternalNmsConnection //: IExternalNmsConnection
    {
        public ExternalNmsConnection()
        {
            Consumers = new ConcurrentDictionary<string, INmsConsumer>();
            ConsumerConnections = new ConcurrentDictionary<string, IConnection>();
        }

        private ILogger _logger;
        public string RequestId { get; set; } = "";
        public string QueueName { get; set; } = "";
        public AcknowledgementMode AcknowledgementMode { get; set; }
        public IConnection ProduerConnection { get; set; }
        public IConnectionFactory ConnectionFactory { get; set; }
        public ConcurrentDictionary<string, IConnection> ConsumerConnections { get; set; }
        public ConcurrentDictionary<string, INmsConsumer> Consumers { get; set; }
        public INmsProducer Producer { get; set; }
        public DateTime? CreateTime { get; set; }

        public void InitFactory(IQueueSendExternalMessage model, IActiveMqDynamicHandler activeMqHandler, ILogger logger, IMemoryCache memCache = null,SmallExternalRequestModel smallModel = null)
        {
            _logger = logger;
            RequestId = model.RequestId;
            QueueName = model.ConnectionName;
            AcknowledgementMode = AcknowledgementMode;

            Producer = NmsProducer.CreateNmsProducer(ProduerConnection, model.AcknowledgementMode, model.WriteQueue,model.DeliveryMode);

            if (string.IsNullOrEmpty(model.ReadQueue))
                return;

            foreach (var item in ConsumerConnections)
                Consumers.GetOrAdd(item.Key, con => NmsConsumer.CreateNmsConsumer(item.Value, model, activeMqHandler, logger,memCache, smallModel));
        }

        public IExternalNmsFactory GetFactory()
        {
            return new ExternalNmsFactory(Producer, Consumers?.FirstOrDefault().Value);
        }

        public bool Dispose()
        {
            try
            {
                DisposeConsumers();
                DisposeConsumerConnections();
                DisposeProducer();
                DisposeProduerConnection();

                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"failed o dispose exernalAmq connecions. queueName:{QueueName}");
                return false;
            }
        }

        #region private methods

        private void DisposeConsumers()
        {
            if (Consumers == null || Consumers.Count == 0)
                return;

            foreach (var consumerConnection in Consumers)
            {
                consumerConnection.Value?.Consumer?.Close();
                consumerConnection.Value?.Consumer?.Dispose();

                consumerConnection.Value?.Destination.Dispose();

                consumerConnection.Value?.Session.Close();
                consumerConnection.Value?.Session.Dispose();
            }

            Consumers.Clear();
        }

        private void DisposeProduerConnection()
        {
            DisposeConnecion(ProduerConnection);
            ProduerConnection = null;
        }

        private void DisposeConsumerConnections()
        {
            if (ConsumerConnections == null || ConsumerConnections.Count == 0)
                return;

            foreach (var consumerConnection in ConsumerConnections)
                DisposeConnecion(consumerConnection.Value);

            ConsumerConnections.Clear();
        }

        private void DisposeProducer()
        {
            Producer?.Producer?.Close();
            Producer?.Producer?.Dispose();

            Producer?.Session?.Close();
            Producer?.Session?.Dispose();

        }

        private void DisposeConnecion(IConnection connection)
        {
            connection?.Stop();
            ConnectionFactoryUtils.ReleaseConnection(connection, ConnectionFactory, false);
            connection?.Close();
            connection?.Dispose();
        }

        #endregion
    }
}
