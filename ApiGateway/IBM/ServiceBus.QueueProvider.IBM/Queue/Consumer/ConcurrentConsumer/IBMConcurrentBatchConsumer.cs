using ServiceBus.QueueProvider.Contract;
using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.Queue.Consumer.IBMConsumers;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.ConcurrentConsumer
{
    public class IBMConcurrentBatchConsumer : IBMConcurrentConsumerTemplateMethod
    {
        public IBMConcurrentBatchConsumer(ILogger logger, IBMConfig consumerConfig, IBMConnectionConfig connectionConfig)
            : base(consumerConfig, connectionConfig, logger)
        {
            if (!consumerConfig.IsBatch)
                ReadyToUse = false;
            else
                CreateConsumers();
        }

        public List<(string nameWithIndex, IQueueConsumer consumer)> GetConsumersWithName()
        {
            return Consumers?.Select((keyValue) => (keyValue.Key, (IQueueConsumer)new IBMConsumerWrapper<IBMConcurrentBatchConsumer>(this))).ToList();
        }

        protected override IBMConsumerTemplateMethod CreateIbmConsumer(IBMConfig consumerConfig, string nameWithIndex)
        {
            return new IBMBatchConsumer(nameWithIndex, ConnectionFactory, consumerConfig, Logger);
        }

        public void RecreateBrokenConsumer(string nameWithIndex)
        {
            if (Consumers.TryRemove(nameWithIndex, out var brokenConsumer))
                brokenConsumer.Dispose();

            var newConsumer = new IBMBatchConsumer(nameWithIndex, ConnectionFactory, ConsumerConfig, Logger);
            Consumers.AddOrUpdate(nameWithIndex, newConsumer, (x, y) => newConsumer);
        }

        public IMessage Receive(string nameWithIndex, int WaitForReciveMessage)
        {
            Consumers.TryGetValue(nameWithIndex, out var consumer);
            if (consumer == null)
            {
                Logger.LogWarning($"Can NOT find consumer. ConsumerName: {nameWithIndex}");
                return null;
            }

            return consumer.Consumer.Receive(WaitForReciveMessage);
        }

        public override void Dispose()
        {
            try
            {
                base.Dispose();
            }
            catch (XMSException ex)
            {
                Logger.LogError(ex, $"error disposing IBMConcurrentBatchConsumer. msg:{ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"error disposing IBMConcurrentBatchConsumer. msg:{ex.Message}");
            }
        }
    }
}
