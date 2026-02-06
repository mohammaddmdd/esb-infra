using IBM.XMS;
using ServiceBus.QueueProvider.IBM.ConnectionHandler;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using ServiceBus.QueueProvider.IBM.Queue.Consumer.IBMConsumers;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.ConcurrentConsumer
{
    public abstract class IBMConcurrentConsumerTemplateMethod : IDisposable
    {
        #region properties & constructors
        protected ConcurrentDictionary<string, IBMConsumerTemplateMethod> Consumers = new();
        protected IBMConfig ConsumerConfig;
        protected IBMConnectionConfig ConnectionConfig;
        protected IConnectionFactory ConnectionFactory;
        protected ILogger Logger;
        public bool ReadyToUse { get; protected set; } = false;

        protected IBMConcurrentConsumerTemplateMethod(IBMConfig consumerConfig, IBMConnectionConfig connectionConfig, ILogger logger)
        {
            ConsumerConfig = consumerConfig;
            ConnectionConfig = connectionConfig;
            Logger = logger;
            ConnectionFactory = IBMConnectionAbstractFactory.Create(ConnectionConfig, logger);
        }

        #endregion

        protected void CreateConsumers()
        {
            for (int i = 0; i < ConsumerConfig.ConsumerConcurrentCount; i++)
            {
                var nameWithIndex = GetNameWithIndex(ConsumerConfig.QueueName, ConsumerConfig.QueueId, i);
                var ibmConsumer = CreateIbmConsumer(ConsumerConfig, nameWithIndex);
                if (ibmConsumer.Consumer != null)
                    Consumers.AddOrUpdate(nameWithIndex, ibmConsumer, (x, y) => ibmConsumer);
            }

            if (Consumers.IsEmpty)
            {
                Logger.LogError($"Can not Create any Consumer for Q : {ConsumerConfig.QueueName}");
                return;
            }

            ReadyToUse = true;

            if (Consumers.Count != ConsumerConfig.ConsumerConcurrentCount)
                Logger.LogWarning($"error in creating some of consumers. requested count : {ConsumerConfig.ConsumerConcurrentCount}. created count: {Consumers.Count}");
        }

        protected abstract IBMConsumerTemplateMethod CreateIbmConsumer(IBMConfig consumerConfig, string nameWithIndex);

        private string GetNameWithIndex(string name, string queueId, int index)
        {
            if (string.IsNullOrEmpty(name))
                return name;
            else
                return name + "/" + queueId + "/" + index.ToString();
        }

        public virtual void Dispose()
        {
            foreach (var consumer in Consumers)
                consumer.Value?.Dispose();

            Consumers.Clear();
        }
    }
}
